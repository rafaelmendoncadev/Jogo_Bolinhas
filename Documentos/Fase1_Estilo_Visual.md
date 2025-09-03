# Paleta de Cores e Estilo Visual - Jogo das Bolinhas

## 1. Paleta de Cores Principal

### 1.1 Cores das Bolinhas
```css
/* Cores principais para as bolinhas */
--bolinha-azul: #4A90E2;      /* Azul vibrante */
--bolinha-verde: #7ED321;     /* Verde vibrante */
--bolinha-vermelho: #D0021B;  /* Vermelho vibrante */
--bolinha-amarelo: #F5A623;   /* Amarelo vibrante */
--bolinha-roxo: #9013FE;      /* Roxo vibrante */
--bolinha-laranja: #FF6B35;   /* Laranja vibrante */
--bolinha-rosa: #E91E63;      /* Rosa vibrante */
--bolinha-ciano: #00BCD4;     /* Ciano vibrante */

/* Gradientes para efeito 3D */
--bolinha-shadow: rgba(0, 0, 0, 0.3);
--bolinha-highlight: rgba(255, 255, 255, 0.4);
```

### 1.2 Cores da Interface
```css
/* Background */
--bg-primary: #1E1E2E;        /* Fundo principal escuro */
--bg-secondary: #2A2A3E;      /* Fundo secundário */
--bg-card: #3A3A4E;           /* Fundo dos cards */

/* Tubos */
--tubo-border: #5A5A6E;       /* Borda dos tubos */
--tubo-fill: #4A4A5E;         /* Preenchimento dos tubos */
--tubo-selected: #FFD700;     /* Tubo selecionado */

/* Estados */
--success: #4CAF50;           /* Verde para sucesso */
--error: #F44336;             /* Vermelho para erro */
--warning: #FF9800;           /* Laranja para aviso */
--info: #2196F3;              /* Azul para informação */

/* Texto */
--text-primary: #FFFFFF;      /* Texto principal */
--text-secondary: #B0B0B0;    /* Texto secundário */
--text-accent: #FFD700;       /* Texto de destaque */
```

## 2. Tipografia

### 2.1 Fontes
```css
/* Font Stack */
--font-primary: 'Nunito', 'Roboto', Arial, sans-serif;
--font-display: 'Fredoka One', 'Comic Sans MS', cursive;

/* Tamanhos */
--font-xl: 2.5rem;    /* Títulos principais */
--font-lg: 1.8rem;    /* Subtítulos */
--font-md: 1.2rem;    /* Texto normal */
--font-sm: 1rem;      /* Texto pequeno */
--font-xs: 0.8rem;    /* Texto muito pequeno */

/* Peso */
--font-light: 300;
--font-regular: 400;
--font-medium: 500;
--font-bold: 700;
--font-black: 900;
```

## 3. Componentes Visuais

### 3.1 Bolinhas
```css
.bolinha {
    width: 35px;
    height: 35px;
    border-radius: 50%;
    box-shadow: 
        inset 0 -3px 6px var(--bolinha-shadow),
        inset 0 3px 6px var(--bolinha-highlight),
        0 2px 4px rgba(0, 0, 0, 0.2);
    transition: all 0.3s ease;
    cursor: pointer;
}

.bolinha:hover {
    transform: scale(1.1);
    box-shadow: 
        inset 0 -3px 6px var(--bolinha-shadow),
        inset 0 3px 6px var(--bolinha-highlight),
        0 4px 8px rgba(0, 0, 0, 0.3);
}
```

### 3.2 Tubos
```css
.tubo {
    width: 60px;
    height: 180px;
    border: 3px solid var(--tubo-border);
    border-radius: 0 0 15px 15px;
    background: linear-gradient(180deg, 
        transparent 0%, 
        var(--tubo-fill) 100%);
    position: relative;
    cursor: pointer;
    transition: all 0.3s ease;
}

.tubo.selecionado {
    border-color: var(--tubo-selected);
    box-shadow: 0 0 15px var(--tubo-selected);
}

.tubo.movimento-valido {
    border-color: var(--success);
    animation: pulse-green 0.5s ease-in-out;
}

.tubo.movimento-invalido {
    border-color: var(--error);
    animation: shake 0.5s ease-in-out;
}
```

### 3.3 Botões
```css
.botao {
    padding: 12px 24px;
    border-radius: 25px;
    border: none;
    font-family: var(--font-primary);
    font-weight: var(--font-medium);
    font-size: var(--font-md);
    cursor: pointer;
    transition: all 0.3s ease;
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2);
}

.botao-primario {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: var(--text-primary);
}

.botao-secundario {
    background: var(--bg-card);
    color: var(--text-secondary);
    border: 2px solid var(--tubo-border);
}

.botao:hover {
    transform: translateY(-2px);
    box-shadow: 0 6px 12px rgba(0, 0, 0, 0.3);
}
```

## 4. Animações

### 4.1 Movimento das Bolinhas
```css
@keyframes mover-bolinha {
    0% { transform: translateY(0) scale(1); }
    50% { transform: translateY(-20px) scale(1.1); }
    100% { transform: translateY(0) scale(1); }
}

@keyframes pulse-green {
    0%, 100% { border-color: var(--success); box-shadow: 0 0 5px var(--success); }
    50% { border-color: var(--success); box-shadow: 0 0 20px var(--success); }
}

@keyframes shake {
    0%, 100% { transform: translateX(0); }
    25% { transform: translateX(-5px); }
    75% { transform: translateX(5px); }
}
```

## 5. Ícones e Elementos Gráficos

### 5.1 Ícones Principais
- **Jogar**: ?? ou ??
- **Voltar**: ?? ou ??
- **Reiniciar**: ?? ou ?
- **Dica**: ?? ou ?
- **Configurações**: ?? ou ?
- **Som**: ??/??
- **Pause**: ??
- **Vitória**: ?? ou ??

### 5.2 Elementos Decorativos
- **Partículas**: Pequenas estrelas ou pontos coloridos
- **Background**: Gradiente sutil com formas geométricas
- **Transições**: Efeitos suaves de fade e slide

## 6. Temas (Futuras Expansões)

### 6.1 Tema Claro
- Background: tons de cinza claro e branco
- Bolinhas: cores mais suaves
- Texto: tons escuros

### 6.2 Tema Neon
- Background: preto
- Bolinhas: cores neon brilhantes
- Efeitos: glow e reflexos

### 6.3 Tema Pastel
- Background: tons pastéis suaves
- Bolinhas: cores pastéis
- Estilo: mais suave e relaxante