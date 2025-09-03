// Jogo das Bolinhas - JavaScript Principal (Fase 2 - Integração com Backend)

class JogoBolinhas {
    constructor() {
        this.gameState = null;
        this.selectedTube = null;
        this.audioManager = new AudioManager();
        this.gameConfig = null;
        this.apiEndpoints = {
            move: '/Game/Move',
            undo: '/Game/Undo',
            restart: '/Game/Restart',
            hint: '/Game/Hint',
            pause: '/Game/Pause',
            resume: '/Game/Resume',
            complete: '/Game/Complete',
            validate: '/Game/ValidateMove'
        };
        this.init();
    }

    async init() {
        console.log('?? Iniciando Jogo das Bolinhas v2.0...');
        
        // Carregar configurações
        await this.loadSettings();
        
        // Configurar event listeners
        this.setupEventListeners();
        
        // Carregar áudio
        await this.audioManager.init();
        
        console.log('? Jogo inicializado com sucesso!');
    }

    async loadSettings() {
        const settings = localStorage.getItem('gameSettings');
        if (settings) {
            this.settings = JSON.parse(settings);
        } else {
            this.settings = {
                audio: {
                    enabled: true,
                    sfxVolume: 0.8,
                    musicVolume: 0.3
                },
                display: {
                    animationsEnabled: true,
                    theme: 'default'
                }
            };
            this.saveSettings();
        }
        this.audioManager.setEnabled(this.settings.audio.enabled);
        this.audioManager.setSfxVolume(this.settings.audio.sfxVolume);
        this.audioManager.setMusicVolume(this.settings.audio.musicVolume);
    }

    saveSettings() {
        localStorage.setItem('gameSettings', JSON.stringify(this.settings));
    }

    // Nova função para carregar estado do jogo vindo do servidor
    loadGameState(gameConfig, tubesData) {
        console.log('?? Carregando estado do jogo do servidor...', gameConfig);
        
        this.gameConfig = gameConfig;
        this.gameState = {
            gameId: gameConfig.gameId,
            levelNumber: gameConfig.levelNumber,
            moveCount: gameConfig.moveCount,
            isCompleted: gameConfig.isCompleted,
            isPaused: gameConfig.isPaused,
            canUndo: gameConfig.canUndo,
            tubes: tubesData
        };

        this.renderGameFromServerData();
        this.updateDisplay();
        
        // Reproduzir música se não estiver pausado
        if (!gameConfig.isPaused) {
            this.audioManager.playMusic('game_ambient');
        }
    }

    renderGameFromServerData() {
        const gameBoard = document.querySelector('.game-board');
        if (!gameBoard) return;
        
        gameBoard.innerHTML = '';
        
        this.gameState.tubes.forEach((tubeData, index) => {
            const tubeElement = this.createTubeElementFromData(tubeData, index);
            gameBoard.appendChild(tubeElement);
        });
    }

    createTubeElementFromData(tubeData, index) {
        const tubeDiv = document.createElement('div');
        tubeDiv.className = 'tubo';
        tubeDiv.dataset.tubeId = tubeData.id;
        
        // Adicionar bolinhas
        tubeData.balls.forEach(ballData => {
            const ballDiv = document.createElement('div');
            ballDiv.className = `bolinha ${ballData.color}`;
            ballDiv.dataset.ballId = ballData.id;
            if (ballData.isSelected) {
                ballDiv.classList.add('selecionada');
            }
            tubeDiv.appendChild(ballDiv);
        });
        
        return tubeDiv;
    }

    setupEventListeners() {
        // Event delegation para tubos e bolinhas
        document.addEventListener('click', (e) => {
            if (e.target.closest('.tubo')) {
                this.handleTubeClick(e.target.closest('.tubo'));
            }
        });

        // Botões de controle
        document.addEventListener('click', (e) => {
            const button = e.target.closest('[data-action]');
            if (button) {
                this.handleControlClick(button.dataset.action);
            }
        });

        // Teclado
        document.addEventListener('keydown', (e) => {
            this.handleKeyPress(e.key);
        });
    }

    async handleTubeClick(tubeElement) {
        if (this.gameState?.isPaused || this.gameState?.isCompleted) {
            return;
        }

        const tubeId = parseInt(tubeElement.dataset.tubeId);
        const tubeData = this.gameState.tubes.find(t => t.id === tubeId);
        
        console.log(`??? Clique no tubo ${tubeId}`, tubeData);
        
        if (this.selectedTube === null) {
            // Selecionar tubo se tiver bolinhas
            if (!tubeData.isEmpty) {
                this.selectTube(tubeId);
                this.audioManager.playSound('ball_select');
            }
        } else {
            // Tentar mover bolinha
            if (this.selectedTube === tubeId) {
                // Desselecionar mesmo tubo
                this.deselectTube();
            } else {
                // Mover para outro tubo
                await this.attemptMove(this.selectedTube, tubeId);
            }
        }
    }

    selectTube(tubeId) {
        this.selectedTube = tubeId;
        this.updateTubeDisplay();
    }

    deselectTube() {
        this.selectedTube = null;
        this.updateTubeDisplay();
    }

    async attemptMove(fromTubeId, toTubeId) {
        try {
            // Mostrar feedback visual imediato
            this.showMovingState(fromTubeId, toTubeId);

            // Fazer requisição para o servidor
            const response = await this.makeApiRequest('move', {
                gameId: this.gameConfig.gameId,
                fromTubeId: fromTubeId,
                toTubeId: toTubeId
            });

            if (response.success) {
                // Movimento válido
                this.audioManager.playSound('ball_move');
                
                // Atualizar estado local
                this.updateGameStateFromResponse(response);
                
                // Animar movimento
                await this.animateMove(fromTubeId, toTubeId);
                
                // Verificar se tubo foi completado
                if (response.isTubeCompleted) {
                    this.audioManager.playSound('tube_complete');
                    this.showTubeCompleteEffect(response.completedTubeId);
                }
                
                // Verificar vitória
                if (response.gameState.isCompleted) {
                    await this.handleVictory();
                }
                
            } else {
                // Movimento inválido
                this.audioManager.playSound('error');
                this.showInvalidMoveEffect(toTubeId);
                console.warn('? Movimento inválido:', response.error);
            }
            
        } catch (error) {
            console.error('? Erro ao executar movimento:', error);
            this.audioManager.playSound('error');
            this.showError('Erro ao executar movimento');
        } finally {
            this.deselectTube();
            this.clearMovingState();
        }
    }

    async makeApiRequest(endpoint, data) {
        const url = this.apiEndpoints[endpoint];
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
            },
            body: JSON.stringify(data)
        });

        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }

        return await response.json();
    }

    updateGameStateFromResponse(response) {
        if (response.gameState) {
            this.gameState.moveCount = response.gameState.moveCount;
            this.gameState.isCompleted = response.gameState.isCompleted;
            this.gameState.canUndo = response.gameState.canUndo;
            this.gameState.progress = response.gameState.progress;
        }
        this.updateDisplay();
    }

    async handleVictory() {
        console.log('?? VITÓRIA!');
        
        this.audioManager.stopMusic();
        this.audioManager.playSound('level_complete');
        
        // Fazer requisição para calcular pontuação
        try {
            const response = await this.makeApiRequest('complete', {
                gameId: this.gameConfig.gameId
            });

            if (response.success) {
                setTimeout(() => {
                    this.showVictoryModal(response);
                }, 1000);
            }
        } catch (error) {
            console.error('Erro ao calcular pontuação:', error);
            this.showVictoryModal({ score: { points: 0, stars: 1, moves: this.gameState.moveCount } });
        }
    }

    showVictoryModal(victoryData) {
        const modal = document.getElementById('victory-modal');
        const statsDiv = document.getElementById('victory-stats');
        const nextLevelBtn = document.getElementById('next-level-btn');
        const completedLevelSpan = document.getElementById('completed-level');

        completedLevelSpan.textContent = this.gameState.levelNumber;

        // Atualizar estatísticas
        statsDiv.innerHTML = `
            <div class="victory-stats">
                <div class="stat-item">
                    <div class="stat-value">${victoryData.score.points}</div>
                    <div class="stat-label">Pontos</div>
                </div>
                <div class="stat-item">
                    <div class="stat-value">${'?'.repeat(victoryData.score.stars)}</div>
                    <div class="stat-label">${victoryData.score.stars} Estrela${victoryData.score.stars > 1 ? 's' : ''}</div>
                </div>
                <div class="stat-item">
                    <div class="stat-value">${victoryData.score.moves}</div>
                    <div class="stat-label">Movimentos</div>
                </div>
                <div class="stat-item">
                    <div class="stat-value">${victoryData.score.time}</div>
                    <div class="stat-label">Tempo</div>
                </div>
            </div>
        `;

        // Configurar botão próximo nível
        if (victoryData.hasNextLevel) {
            nextLevelBtn.style.display = 'inline-block';
            nextLevelBtn.onclick = () => this.goToNextLevel(victoryData.nextLevel);
        } else {
            nextLevelBtn.style.display = 'none';
        }

        modal.classList.add('show');
    }

    goToNextLevel(nextLevel) {
        window.location.href = `/Game/Index/${nextLevel}`;
    }

    // Métodos de controle
    async handleControlClick(action) {
        try {
            switch (action) {
                case 'undo':
                    await this.undoLastMove();
                    break;
                case 'restart':
                    await this.restartLevel();
                    break;
                case 'hint':
                    await this.showHint();
                    break;
                case 'settings':
                    this.showSettings();
                    break;
                case 'back':
                    this.goBack();
                    break;
            }
        } catch (error) {
            console.error(`Erro ao executar ação ${action}:`, error);
            this.showError('Erro ao executar ação');
        }
    }

    async undoLastMove() {
        if (!this.gameState?.canUndo) return;

        try {
            const response = await this.makeApiRequest('undo', {
                gameId: this.gameConfig.gameId
            });

            if (response.success) {
                this.audioManager.playSound('undo');
                this.updateGameStateFromResponse(response);
                
                // Recarregar a página para atualizar a visualização dos tubos
                // (em uma implementação mais avançada, poderíamos fazer isso via JavaScript)
                window.location.reload();
            }
        } catch (error) {
            console.error('Erro ao desfazer movimento:', error);
            this.showError('Erro ao desfazer movimento');
        }
    }

    async restartLevel() {
        if (confirm('Tem certeza que deseja reiniciar o nível?')) {
            try {
                const response = await this.makeApiRequest('restart', {
                    gameId: this.gameConfig.gameId
                });

                if (response.success) {
                    window.location.reload();
                }
            } catch (error) {
                console.error('Erro ao reiniciar nível:', error);
                this.showError('Erro ao reiniciar nível');
            }
        }
    }

    async showHint() {
        try {
            const response = await this.makeApiRequest('hint', {
                gameId: this.gameConfig.gameId
            });

            if (response.success && response.hint) {
                this.highlightHint(response.hint.fromTube, response.hint.toTube);
                console.log('?? Dica:', `Mover do tubo ${response.hint.fromTube} para ${response.hint.toTube}`);
            } else {
                this.showError('Nenhuma dica disponível no momento');
            }
        } catch (error) {
            console.error('Erro ao obter dica:', error);
            this.showError('Erro ao obter dica');
        }
    }

    highlightHint(fromTubeId, toTubeId) {
        // Destacar os tubos da dica
        const fromTube = document.querySelector(`[data-tube-id="${fromTubeId}"]`);
        const toTube = document.querySelector(`[data-tube-id="${toTubeId}"]`);

        if (fromTube && toTube) {
            fromTube.classList.add('hint-from');
            toTube.classList.add('hint-to');

            setTimeout(() => {
                fromTube.classList.remove('hint-from');
                toTube.classList.remove('hint-to');
            }, 3000);
        }
    }

    async pauseGame() {
        try {
            const response = await this.makeApiRequest('pause', {
                gameId: this.gameConfig.gameId
            });

            if (response.success) {
                this.gameState.isPaused = response.isPaused;
                this.audioManager.stopMusic();
                document.getElementById('pause-modal').classList.add('show');
            }
        } catch (error) {
            console.error('Erro ao pausar jogo:', error);
        }
    }

    async resumeGame() {
        try {
            const response = await this.makeApiRequest('resume', {
                gameId: this.gameConfig.gameId
            });

            if (response.success) {
                this.gameState.isPaused = response.isPaused;
                this.audioManager.playMusic('game_ambient');
            }
        } catch (error) {
            console.error('Erro ao retomar jogo:', error);
        }
    }

    togglePause() {
        if (this.gameState?.isPaused) {
            this.resumeGame();
        } else {
            this.pauseGame();
        }
    }

    // Métodos de feedback visual
    showMovingState(fromTubeId, toTubeId) {
        const fromTube = document.querySelector(`[data-tube-id="${fromTubeId}"]`);
        const toTube = document.querySelector(`[data-tube-id="${toTubeId}"]`);
        
        if (fromTube) fromTube.classList.add('moving-from');
        if (toTube) toTube.classList.add('moving-to');
    }

    clearMovingState() {
        document.querySelectorAll('.moving-from, .moving-to').forEach(element => {
            element.classList.remove('moving-from', 'moving-to');
        });
    }

    showInvalidMoveEffect(tubeId) {
        const tubeElement = document.querySelector(`[data-tube-id="${tubeId}"]`);
        if (tubeElement) {
            tubeElement.classList.add('movimento-invalido');
            setTimeout(() => {
                tubeElement.classList.remove('movimento-invalido');
            }, 500);
        }
    }

    showTubeCompleteEffect(tubeId) {
        const tubeElement = document.querySelector(`[data-tube-id="${tubeId}"]`);
        if (tubeElement) {
            tubeElement.classList.add('movimento-valido');
            setTimeout(() => {
                tubeElement.classList.remove('movimento-valido');
            }, 1000);
        }
    }

    updateDisplay() {
        this.updateTubeDisplay();
        this.updateGameInfo();
    }

    updateTubeDisplay() {
        document.querySelectorAll('.tubo').forEach((tubeElement, index) => {
            tubeElement.classList.remove('selecionado');
            
            const tubeId = parseInt(tubeElement.dataset.tubeId);
            if (this.selectedTube === tubeId) {
                tubeElement.classList.add('selecionado');
            }
        });
    }

    updateGameInfo() {
        const moveCountElement = document.querySelector('[data-info="moves"]');
        const progressElement = document.querySelector('#game-progress');
        
        if (moveCountElement && this.gameState) {
            moveCountElement.textContent = this.gameState.moveCount;
        }
        
        if (progressElement && this.gameState) {
            progressElement.textContent = `${Math.round(this.gameState.progress || 0)}%`;
        }

        // Atualizar botão de undo
        const undoButton = document.querySelector('[data-action="undo"]');
        if (undoButton) {
            undoButton.disabled = !this.gameState?.canUndo;
        }
    }

    async animateMove(fromTubeId, toTubeId) {
        if (!this.settings.display.animationsEnabled) return;
        
        return new Promise(resolve => {
            setTimeout(resolve, 300);
        });
    }

    handleKeyPress(key) {
        switch (key) {
            case 'Escape':
                this.deselectTube();
                break;
            case 'u':
            case 'U':
                this.undoLastMove();
                break;
            case 'r':
            case 'R':
                this.restartLevel();
                break;
            case 'h':
            case 'H':
                this.showHint();
                break;
        }
    }

    showSettings() {
        // Implementar modal de configurações
        console.log('?? Configurações');
        // Por enquanto, redirecionar para a página de configurações
        window.location.href = '/Game/Settings';
    }

    goBack() {
        if (confirm('Tem certeza que deseja voltar ao menu?')) {
            window.location.href = '/Game/Menu';
        }
    }

    showError(message) {
        console.error('?', message);
        // Implementar toast ou modal de erro
        alert(message); // Temporário
    }
}

// AudioManager mantém a mesma implementação da Fase 1
class AudioManager {
    constructor() {
        this.sounds = new Map();
        this.music = new Map();
        this.enabled = true;
        this.sfxVolume = 0.8;
        this.musicVolume = 0.3;
    }

    async init() {
        // Carregar sons essenciais
        await this.loadSound('ball_select', '/audio/ball_select.mp3');
        await this.loadSound('ball_move', '/audio/ball_move.mp3');
        await this.loadSound('error', '/audio/error.mp3');
        await this.loadSound('tube_complete', '/audio/tube_complete.mp3');
        await this.loadSound('level_complete', '/audio/level_complete.mp3');
        await this.loadSound('undo', '/audio/undo.mp3');
        
        console.log('?? Sistema de áudio inicializado');
    }

    async loadSound(name, url) {
        try {
            const audio = new Audio(url);
            audio.preload = 'auto';
            this.sounds.set(name, audio);
        } catch (error) {
            console.warn(`?? Erro ao carregar som ${name}:`, error);
        }
    }

    playSound(name, volume = 1.0) {
        if (!this.enabled) return;
        
        const sound = this.sounds.get(name);
        if (sound) {
            try {
                sound.currentTime = 0;
                sound.volume = this.sfxVolume * volume;
                sound.play().catch(e => console.warn('Erro ao reproduzir som:', e));
            } catch (error) {
                console.warn(`Erro ao reproduzir som ${name}:`, error);
            }
        }
    }

    playMusic(name, loop = true) {
        if (!this.enabled) return;
        console.log(`?? Reproduzindo música: ${name}`);
    }

    stopMusic() {
        console.log('?? Música parada');
    }

    setEnabled(enabled) {
        this.enabled = enabled;
    }

    setSfxVolume(volume) {
        this.sfxVolume = Math.max(0, Math.min(1, volume));
    }

    setMusicVolume(volume) {
        this.musicVolume = Math.max(0, Math.min(1, volume));
    }
}

// Inicializar jogo quando DOM estiver pronto
let jogoBolinhas;

document.addEventListener('DOMContentLoaded', () => {
    console.log('?? DOM carregado, inicializando engine do jogo...');
    jogoBolinhas = new JogoBolinhas();
    
    // Atualizar tempo a cada segundo se o jogo estiver ativo
    setInterval(() => {
        if (jogoBolinhas.gameState && !jogoBolinhas.gameState.isPaused && !jogoBolinhas.gameState.isCompleted) {
            const timeElement = document.querySelector('[data-info="time"]');
            if (timeElement) {
                // O tempo é atualizado pelo servidor, mas podemos mostrar um contador local
                const startTime = new Date().getTime();
                // Implementar contador local se necessário
            }
        }
    }, 1000);
});

// Exportar para uso global
window.JogoBolinhas = JogoBolinhas;
window.jogoBolinhas = jogoBolinhas;