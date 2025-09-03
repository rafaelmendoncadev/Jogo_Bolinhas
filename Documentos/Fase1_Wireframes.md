# Wireframes e Protótipos - Jogo das Bolinhas Coloridas

## 1. Tela Inicial (Menu Principal)
```
+------------------------------+
|        BOLINHAS GAME         |
|                              |
|      [?? JOGAR]              |
|      [?? INSTRUÇÕES]         |
|      [?? CONFIGURAÇÕES]      |
|      [?? NÍVEIS]             |
|                              |
+------------------------------+
```

## 2. Tela de Instruções
```
+------------------------------+
|     COMO JOGAR               |
| [?? VOLTAR]                   |
|                              |
| • Mova apenas bolinhas do    |
|   topo dos tubos             |
| • Coloque bolinhas apenas    |
|   em tubos vazios ou com     |
|   a mesma cor no topo        |
| • Organize todas as cores    |
|   em tubos separados         |
|                              |
| [?? COMEÇAR A JOGAR]         |
+------------------------------+
```

## 3. Tela de Jogo Principal
```
+------------------------------+
| Nível: 1    Movimentos: 12   |
| [??] [??] [??] [??]          |
|                              |
|  ??  ??  ??     [ ]    [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
| ____  ____  ____    ____  ____|
|  T1   T2   T3      T4    T5  |
|                              |
| Toque para selecionar tubo  |
+------------------------------+
```

## 4. Estados de Interação
### 4.1 Tubo Selecionado
```
|  ??  ??  ??     [ ]    [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
| ____  ????  ____    ____  ____|
|  T1   T2*  T3      T4    T5  |
```

### 4.2 Movimento Válido (Verde)
```
|  ??  ??  ??     [??]   [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
| ____  ____  ____   ????????  ____|
```

### 4.3 Movimento Inválido (Vermelho)
```
|  ??  ??  ??     [??]   [ ]   |
|  ??  ??  ??     [??]   [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
|  ??  ??  ??     [ ]    [ ]   |
| ____  ____  ____   ????????  ____|
```

## 5. Tela de Vitória
```
+------------------------------+
|          ?? PARABÉNS! ??     |
|                              |
|       Nível Completo!        |
|                              |
|    Movimentos: 25/30 ???   |
|    Tempo: 02:45              |
|                              |
|    [?? PRÓXIMO NÍVEL]        |
|    [?? JOGAR NOVAMENTE]      |
|    [?? MENU PRINCIPAL]       |
+------------------------------+
```

## 6. Responsividade
### 6.1 Desktop (1200px+)
- 5-7 tubos por linha
- Bolinhas maiores (40px)
- Botões com texto

### 6.2 Tablet (768px - 1199px)
- 4-5 tubos por linha
- Bolinhas médias (35px)
- Botões com ícones e texto

### 6.3 Mobile (320px - 767px)
- 3-4 tubos por linha
- Bolinhas menores (30px)
- Botões apenas com ícones
- Interface mais compacta