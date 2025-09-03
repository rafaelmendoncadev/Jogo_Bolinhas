# Plano de Sons e Áudio - Jogo das Bolinhas

## 1. Visão Geral do Design de Áudio

### 1.1 Filosofia Sonora
- **Estilo**: Minimalista e satisfatório
- **Tom**: Relaxante mas envolvente
- **Função**: Feedback imediato e atmosfera agradável
- **Acessibilidade**: Sons distintivos para diferentes ações

### 1.2 Arquitetura de Áudio
```
Audio/
??? SFX/                    # Efeitos sonoros
?   ??? UI/                 # Interface do usuário
?   ?   ??? click.mp3       # Click geral
?   ?   ??? hover.mp3       # Hover em botões
?   ?   ??? back.mp3        # Voltar/cancelar
?   ?   ??? menu_open.mp3   # Abrir menu
?   ??? Game/               # Sons do jogo
?   ?   ??? ball_select.mp3 # Selecionar bolinha
?   ?   ??? ball_move.mp3   # Movimento válido
?   ?   ??? ball_drop.mp3   # Bolinha caindo no tubo
?   ?   ??? error.mp3       # Movimento inválido
?   ?   ??? undo.mp3        # Desfazer movimento
?   ?   ??? tube_complete.mp3 # Tubo completado
?   ??? Victory/            # Sons de vitória
?       ??? level_complete.mp3
?       ??? perfect_score.mp3
?       ??? celebration.mp3
??? Music/                  # Músicas de fundo
?   ??? menu_theme.mp3      # Tema do menu
?   ??? game_ambient.mp3    # Música ambiente do jogo
?   ??? victory_fanfare.mp3 # Fanfarra de vitória
??? Voice/                  # Narração (futuro)
    ??? instructions.mp3
    ??? tips.mp3
```

## 2. Efeitos Sonoros (SFX)

### 2.1 Sons da Interface

#### UI_Click
- **Arquivo**: `click.mp3`
- **Duração**: 0.1s
- **Frequência**: 800-1200Hz
- **Uso**: Click em botões, confirmações
- **Volume**: 70%
- **Características**: Som curto e agradável, como "pop" suave

#### UI_Hover
- **Arquivo**: `hover.mp3`
- **Duração**: 0.05s
- **Frequência**: 1000-1500Hz
- **Uso**: Hover sobre elementos interativos
- **Volume**: 40%
- **Características**: Som muito sutil, como "whoosh" mínimo

#### UI_Back
- **Arquivo**: `back.mp3`
- **Duração**: 0.2s
- **Frequência**: 600-800Hz
- **Uso**: Voltar, cancelar, fechar
- **Volume**: 60%
- **Características**: Som descendente, indicando retorno

### 2.2 Sons do Jogo

#### Game_BallSelect
- **Arquivo**: `ball_select.mp3`
- **Duração**: 0.15s
- **Frequência**: 1200-1600Hz
- **Uso**: Selecionar bolinha ou tubo
- **Volume**: 80%
- **Características**: Som cristalino, como "ting" de sino pequeno

#### Game_BallMove
- **Arquivo**: `ball_move.mp3`
- **Duração**: 0.3s
- **Frequência**: 900-1300Hz
- **Uso**: Movimento válido da bolinha
- **Volume**: 75%
- **Características**: Som satisfatório de movimento, como "swoosh" melodioso

#### Game_BallDrop
- **Arquivo**: `ball_drop.mp3`
- **Duração**: 0.4s
- **Frequência**: 700-1000Hz
- **Uso**: Bolinha chegando ao destino
- **Volume**: 70%
- **Características**: Som de "plop" macio, como gota caindo na água

#### Game_Error
- **Arquivo**: `error.mp3`
- **Duração**: 0.2s
- **Frequência**: 300-500Hz
- **Uso**: Movimento inválido
- **Volume**: 65%
- **Características**: Som baixo e curto, indicando erro sem ser agressivo

#### Game_Undo
- **Arquivo**: `undo.mp3`
- **Duração**: 0.25s
- **Frequência**: 800-1200Hz
- **Uso**: Desfazer movimento
- **Volume**: 70%
- **Características**: Som reverso, como "rewind" suave

#### Game_TubeComplete
- **Arquivo**: `tube_complete.mp3`
- **Duração**: 0.6s
- **Frequência**: 1000-2000Hz
- **Uso**: Completar um tubo (uma cor)
- **Volume**: 85%
- **Características**: Acorde simples ascendente, celebrativo

### 2.3 Sons de Vitória

#### Victory_LevelComplete
- **Arquivo**: `level_complete.mp3`
- **Duração**: 2.0s
- **Frequência**: 500-2000Hz
- **Uso**: Completar um nível
- **Volume**: 90%
- **Características**: Melodia alegre e satisfatória

#### Victory_PerfectScore
- **Arquivo**: `perfect_score.mp3`
- **Duração**: 3.0s
- **Frequência**: 600-2500Hz
- **Uso**: Completar nível com pontuação perfeita
- **Volume**: 95%
- **Características**: Fanfarra especial com sparkles sonoros

## 3. Música de Fundo

### 3.1 Menu Theme
- **Arquivo**: `menu_theme.mp3`
- **Duração**: 2:30 (loop)
- **BPM**: 100
- **Estilo**: Ambient eletrônico suave
- **Instrumentos**: Sintetizadores suaves, pads
- **Volume**: 30%
- **Mood**: Relaxante, convidativo

### 3.2 Game Ambient
- **Arquivo**: `game_ambient.mp3`
- **Duração**: 4:00 (loop)
- **BPM**: 80
- **Estilo**: Ambient minimalista
- **Instrumentos**: Pads, texturas, sons da natureza sutil
- **Volume**: 25%
- **Mood**: Concentração, calma

### 3.3 Victory Fanfare
- **Arquivo**: `victory_fanfare.mp3`
- **Duração**: 0:15
- **BPM**: 120
- **Estilo**: Orquestral leve
- **Instrumentos**: Cordas, metais suaves
- **Volume**: 80%
- **Mood**: Celebrativo, satisfatório

## 4. Sistema de Áudio Técnico

### 4.1 Classe AudioManager
```javascript
class AudioManager {
    constructor() {
        this.sounds = new Map();
        this.music = new Map();
        this.masterVolume = 1.0;
        this.sfxVolume = 0.8;
        this.musicVolume = 0.3;
        this.enabled = true;
    }
    
    async loadAudio(category, name, url) {
        // Carregamento otimizado de áudio
    }
    
    playSound(name, volume = 1.0) {
        // Reprodução de efeitos sonoros
    }
    
    playMusic(name, loop = true, fadeIn = true) {
        // Reprodução de música de fundo
    }
    
    setVolume(category, volume) {
        // Controle de volume por categoria
    }
}
```

### 4.2 Configurações de Áudio
```json
{
  "audio": {
    "enabled": true,
    "masterVolume": 1.0,
    "categories": {
      "sfx": {
        "volume": 0.8,
        "enabled": true
      },
      "music": {
        "volume": 0.3,
        "enabled": true
      }
    },
    "preload": [
      "click", "ball_select", "ball_move", "error"
    ]
  }
}
```

## 5. Implementação por Ações

### 5.1 Interações com Bolinha
```javascript
// Selecionar bolinha
onBallSelect(ballElement) {
    audioManager.playSound('ball_select');
    ballElement.classList.add('selected');
}

// Movimento válido
onValidMove(fromTube, toTube, ball) {
    audioManager.playSound('ball_move');
    setTimeout(() => {
        audioManager.playSound('ball_drop');
    }, 300);
}

// Movimento inválido
onInvalidMove() {
    audioManager.playSound('error');
    // Vibração em dispositivos móveis
    if (navigator.vibrate) {
        navigator.vibrate(100);
    }
}
```

### 5.2 Eventos de Jogo
```javascript
// Completar tubo
onTubeComplete(tubeIndex) {
    audioManager.playSound('tube_complete');
    showTubeCompleteEffect(tubeIndex);
}

// Vitória do nível
onLevelComplete(score, stars) {
    audioManager.stopMusic('game_ambient');
    
    if (stars === 3) {
        audioManager.playSound('perfect_score');
    } else {
        audioManager.playSound('level_complete');
    }
    
    setTimeout(() => {
        audioManager.playMusic('victory_fanfare', false);
    }, 500);
}

// Desfazer movimento
onUndo() {
    audioManager.playSound('undo');
}
```

## 6. Configurações de Usuário

### 6.1 Painel de Áudio
```html
<div class="audio-settings">
    <h3>Configurações de Áudio</h3>
    
    <div class="setting-group">
        <label>Volume Geral</label>
        <input type="range" id="master-volume" min="0" max="100" value="80">
        <span class="volume-display">80%</span>
    </div>
    
    <div class="setting-group">
        <label>Efeitos Sonoros</label>
        <input type="range" id="sfx-volume" min="0" max="100" value="80">
        <button class="test-sound" data-sound="ball_move">??</button>
    </div>
    
    <div class="setting-group">
        <label>Música de Fundo</label>
        <input type="range" id="music-volume" min="0" max="100" value="30">
        <button class="toggle-music">??</button>
    </div>
    
    <div class="setting-group">
        <label>
            <input type="checkbox" id="audio-enabled" checked>
            Ativar Áudio
        </label>
    </div>
</div>
```

## 7. Otimizações e Performance

### 7.1 Estratégias de Carregamento
- **Preload**: Carregar sons essenciais na inicialização
- **Lazy Load**: Carregar músicas e sons especiais sob demanda
- **Compression**: Usar formatos otimizados (MP3, OGG)
- **Caching**: Cache inteligente com Web Audio API

### 7.2 Formatos de Áudio
```javascript
const audioFormats = {
    primary: 'mp3',    // Compatibilidade universal
    fallback: 'ogg',   // Backup para navegadores que não suportam MP3
    quality: {
        sfx: '128kbps',     // Qualidade adequada para efeitos
        music: '192kbps'    // Qualidade maior para música
    }
};
```

### 7.3 Web Audio API
```javascript
class WebAudioManager {
    constructor() {
        this.context = new (window.AudioContext || window.webkitAudioContext)();
        this.gainNode = this.context.createGain();
        this.gainNode.connect(this.context.destination);
    }
    
    createBuffer(arrayBuffer) {
        return this.context.decodeAudioData(arrayBuffer);
    }
    
    playBuffer(buffer, volume = 1.0) {
        const source = this.context.createBufferSource();
        const gainNode = this.context.createGain();
        
        source.buffer = buffer;
        gainNode.gain.value = volume;
        
        source.connect(gainNode);
        gainNode.connect(this.gainNode);
        source.start();
        
        return source;
    }
}
```

## 8. Acessibilidade Sonora

### 8.1 Opções de Acessibilidade
- **Visual Audio Cues**: Indicadores visuais para cada som
- **Subtitle Mode**: Textos descritivos para ações sonoras
- **Frequency Options**: Ajuste de frequências para diferentes necessidades
- **Vibration Feedback**: Feedback tátil em dispositivos móveis

### 8.2 Indicadores Visuais
```css
.audio-indicator {
    position: absolute;
    top: 10px;
    right: 10px;
    background: rgba(0, 0, 0, 0.7);
    color: white;
    padding: 5px 10px;
    border-radius: 15px;
    font-size: 12px;
    opacity: 0;
    transition: opacity 0.3s ease;
}

.audio-indicator.show {
    opacity: 1;
}

.audio-indicator.success { border-left: 4px solid #4CAF50; }
.audio-indicator.error { border-left: 4px solid #F44336; }
.audio-indicator.info { border-left: 4px solid #2196F3; }
```

## 9. Cronograma de Implementação de Áudio

### 9.1 Fase 1 (Atual)
- [ ] Sistema básico de áudio
- [ ] Sons essenciais (click, move, error)
- [ ] Controles de volume
- [ ] Música de fundo simples

### 9.2 Fase 2
- [ ] Sons especiais para vitória
- [ ] Efeitos de transição
- [ ] Otimizações de performance
- [ ] Testes de compatibilidade

### 9.3 Fase 3
- [ ] Sistema de acessibilidade
- [ ] Múltiplos temas sonoros
- [ ] Narração e dicas faladas
- [ ] Analytics de uso de áudio