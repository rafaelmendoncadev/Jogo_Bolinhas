# Requisitos Detalhados - Jogo das Bolinhas Coloridas

## 1. Requisitos Funcionais

### 1.1 Gerenciamento de Jogo

#### RF001 - Iniciar Novo Jogo
- **Descrição**: O sistema deve permitir que o usuário inicie um novo jogo selecionando um nível
- **Critérios de Aceitação**:
  - O jogo deve carregar o nível selecionado com a configuração correta de tubos e bolinhas
  - O cronômetro deve iniciar quando o primeiro movimento for feito
  - O contador de movimentos deve ser zerado
  - O histórico de movimentos deve ser limpo
- **Prioridade**: Alta
- **Complexidade**: Média

#### RF002 - Movimentação de Bolinhas
- **Descrição**: O usuário deve poder mover bolinhas entre tubos seguindo as regras do jogo
- **Critérios de Aceitação**:
  - Apenas a bolinha do topo pode ser movida
  - A bolinha só pode ser colocada em tubo vazio ou com bolinha da mesma cor no topo
  - O movimento deve ser validado antes da execução
  - Animação suave deve acompanhar o movimento
  - Contador de movimentos deve ser incrementado
- **Prioridade**: Alta
- **Complexidade**: Alta

#### RF003 - Validação de Movimentos
- **Descrição**: O sistema deve validar todos os movimentos antes de executá-los
- **Critérios de Aceitação**:
  - Verificar se o tubo de origem não está vazio
  - Verificar se o tubo de destino não está cheio
  - Verificar compatibilidade de cores
  - Exibir feedback visual para movimentos inválidos
  - Reproduzir som de erro para movimentos inválidos
- **Prioridade**: Alta
- **Complexidade**: Média

#### RF004 - Detecção de Vitória
- **Descrição**: O sistema deve detectar quando o jogador completou o nível
- **Critérios de Aceitação**:
  - Todos os tubos com bolinhas devem conter apenas uma cor
  - Tubos vazios são permitidos
  - Exibir tela de vitória com estatísticas
  - Calcular pontuação baseada em movimentos e tempo
  - Desbloquear próximo nível
- **Prioridade**: Alta
- **Complexidade**: Média

#### RF005 - Sistema de Desfazer (Undo)
- **Descrição**: O jogador deve poder desfazer o último movimento realizado
- **Critérios de Aceitação**:
  - Botão de undo sempre visível mas desabilitado quando não há movimentos
  - Desfazer deve reverter exatamente o último movimento
  - Contador de movimentos deve ser decrementado
  - Máximo de 10 undos por nível
  - Histórico deve ser mantido durante a sessão
- **Prioridade**: Média
- **Complexidade**: Média

### 1.2 Interface de Usuário

#### RF006 - Menu Principal
- **Descrição**: Tela inicial com opções de navegação
- **Critérios de Aceitação**:
  - Botão "Jogar" para acessar seleção de níveis
  - Botão "Instruções" para tutorial
  - Botão "Configurações" para ajustes
  - Design responsivo para diferentes dispositivos
- **Prioridade**: Alta
- **Complexidade**: Baixa

#### RF007 - Seleção de Níveis
- **Descrição**: Interface para escolher o nível a ser jogado
- **Critérios de Aceitação**:
  - Exibir níveis em grade com visualização do progresso
  - Níveis bloqueados devem estar claramente identificados
  - Mostrar melhor pontuação e estrelas obtidas
  - Permitir filtro por dificuldade
- **Prioridade**: Média
- **Complexidade**: Média

#### RF008 - Tela de Instruções
- **Descrição**: Tutorial explicando como jogar
- **Critérios de Aceitação**:
  - Explicação clara das regras
  - Exemplos visuais interativos
  - Tutorial passo-a-passo para iniciantes
  - Possibilidade de pular tutorial
- **Prioridade**: Média
- **Complexidade**: Baixa

#### RF009 - Configurações
- **Descrição**: Painel para ajustar preferências do jogo
- **Critérios de Aceitação**:
  - Controle de volume de som e música
  - Opção para desabilitar animações
  - Seleção de tema visual
  - Reset de progresso com confirmação
- **Prioridade**: Baixa
- **Complexidade**: Baixa

### 1.3 Sistema de Níveis

#### RF010 - Carregamento de Níveis
- **Descrição**: Sistema deve carregar configurações de níveis de arquivos externos
- **Critérios de Aceitação**:
  - Níveis definidos em formato JSON
  - Validação da configuração ao carregar
  - Fallback para níveis padrão em caso de erro
  - Cache de níveis carregados
- **Prioridade**: Alta
- **Complexidade**: Média

#### RF011 - Progressão de Dificuldade
- **Descrição**: Níveis devem ter dificuldade progressiva
- **Critérios de Aceitação**:
  - Níveis 1-10: 3-4 cores, 5-6 tubos
  - Níveis 11-25: 4-5 cores, 6-7 tubos
  - Níveis 26+: 5+ cores, 7+ tubos
  - Mecânicas especiais em níveis avançados
- **Prioridade**: Média
- **Complexidade**: Baixa

### 1.4 Sistema de Pontuação

#### RF012 - Cálculo de Pontuação
- **Descrição**: Sistema deve calcular pontuação baseada em performance
- **Critérios de Aceitação**:
  - Pontos base por completar o nível
  - Bônus por completar com poucos movimentos
  - Bônus por completar rapidamente
  - Sistema de estrelas (1-3) baseado na performance
- **Prioridade**: Baixa
- **Complexidade**: Média

#### RF013 - Persistência de Progresso
- **Descrição**: Progresso do jogador deve ser salvo localmente
- **Critérios de Aceitação**:
  - Salvar automaticamente ao completar nível
  - Salvar configurações do usuário
  - Recuperar progresso ao reiniciar aplicação
  - Opção para exportar/importar dados
- **Prioridade**: Média
- **Complexidade**: Média

## 2. Requisitos Não Funcionais

### 2.1 Performance

#### RNF001 - Tempo de Resposta
- **Descrição**: Interface deve responder rapidamente às interações do usuário
- **Critérios**:
  - Movimentos devem ter resposta visual em < 100ms
  - Carregamento de níveis em < 2 segundos
  - Animações fluidas a 60 FPS
- **Prioridade**: Alta

#### RNF002 - Uso de Memória
- **Descrição**: Aplicação deve usar memória de forma eficiente
- **Critérios**:
  - Máximo 100MB de RAM em dispositivos móveis
  - Garbage collection eficiente
  - Cache inteligente de recursos
- **Prioridade**: Média

### 2.2 Usabilidade

#### RNF003 - Responsividade
- **Descrição**: Interface deve adaptar-se a diferentes tamanhos de tela
- **Critérios**:
  - Suporte para telas de 320px a 1920px+
  - Touch-friendly em dispositivos móveis
  - Layout otimizado para tablets
- **Prioridade**: Alta

#### RNF004 - Acessibilidade
- **Descrição**: Jogo deve ser acessível a usuários com deficiências
- **Critérios**:
  - Contraste adequado para daltônicos
  - Suporte a navegação por teclado
  - Textos alternativos para imagens
  - Tamanhos de fonte ajustáveis
- **Prioridade**: Média

### 2.3 Compatibilidade

#### RNF005 - Navegadores
- **Descrição**: Compatibilidade com principais navegadores
- **Critérios**:
  - Chrome 90+, Firefox 88+, Safari 14+, Edge 90+
  - Funcionalidade básica em navegadores mais antigos
  - Progressive Web App (PWA) capabilities
- **Prioridade**: Alta

#### RNF006 - Dispositivos
- **Descrição**: Funcionamento em diferentes tipos de dispositivos
- **Critérios**:
  - Desktop, tablet e smartphone
  - iOS 12+ e Android 8+
  - Suporte a touch e mouse/teclado
- **Prioridade**: Alta

### 2.4 Segurança

#### RNF007 - Dados do Usuário
- **Descrição**: Proteção adequada dos dados do usuário
- **Critérios**:
  - Dados armazenados apenas localmente
  - Não coleta de informações pessoais
  - Opção para limpar todos os dados
- **Prioridade**: Média

## 3. Requisitos de Sistema

### 3.1 Ambiente de Desenvolvimento

#### RS001 - Tecnologias Base
- **Framework**: ASP.NET Core 8.0 com Razor Pages
- **Frontend**: HTML5, CSS3, JavaScript ES6+
- **Styling**: CSS Grid/Flexbox, CSS Animations
- **Build**: .NET CLI, npm para recursos frontend

#### RS002 - Ferramentas de Desenvolvimento
- **IDE**: Visual Studio 2022 ou VS Code
- **Controle de Versão**: Git
- **Testing**: xUnit para testes unitários
- **Debugging**: Chrome DevTools, VS Debugger

### 3.2 Estrutura de Arquivos

#### RS003 - Organização de Código
- **Models**: Separação clara entre entidades e ViewModels
- **Services**: Lógica de negócio isolada
- **Controllers**: Thin controllers, logic em services
- **Views**: Componentes reutilizáveis e layouts consistentes

#### RS004 - Recursos Estáticos
- **CSS**: Modularização por componente
- **JavaScript**: Modules ES6 para organização
- **Imagens**: Otimização para web (WebP quando possível)
- **Audio**: Formatos comprimidos (MP3/OGG)

## 4. Critérios de Qualidade

### 4.1 Testes

#### CQ001 - Cobertura de Testes
- **Unitários**: Mínimo 80% de cobertura para services e models
- **Integração**: Testes de fluxo completo do jogo
- **E2E**: Testes automatizados para cenários principais

#### CQ002 - Qualidade de Código
- **Linting**: Configuração do ESLint para JavaScript
- **Formatting**: Prettier para formatação consistente
- **Code Review**: Revisão obrigatória para mudanças principais

### 4.2 Performance

#### CQ003 - Métricas de Performance
- **Lighthouse Score**: Mínimo 90 em Performance
- **Bundle Size**: JavaScript total < 500KB
- **Image Optimization**: Todas as imagens otimizadas

### 4.3 Manutenibilidade

#### CQ004 - Documentação
- **Código**: Comentários para lógica complexa
- **API**: Documentação de endpoints
- **README**: Instruções de setup e deployment
- **Changelog**: Histórico de versões e mudanças

## 5. Restrições e Limitações

### 5.1 Restrições Técnicas
- **Browser Support**: Não suportar Internet Explorer
- **Offline**: Funcionamento apenas online (Fase 1)
- **Multiplayer**: Não implementado na Fase 1
- **Backend**: Sem persistência no servidor (Fase 1)

### 5.2 Restrições de Negócio
- **Monetização**: Não implementada na Fase 1
- **Analytics**: Apenas básicos (local storage)
- **Social Features**: Não implementadas na Fase 1
- **Cloud Save**: Não implementado na Fase 1

### 5.3 Limitações de Escopo
- **Níveis**: Máximo 30 níveis na Fase 1
- **Temas**: Apenas tema padrão na Fase 1
- **Idiomas**: Apenas português na Fase 1
- **Achievements**: Sistema básico apenas