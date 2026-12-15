# Fuga da Galáxia

Este é o meu projeto final da disciplina de Game Development (UniFECAF): um jogo de plataforma 2D feito na Unity.

![Menu do jogo](Docs/prints/01_menu.png)

## Como jogar

1. Baixe o `FugaDaGalaxia.zip` na aba **Releases** aqui do repositório.
2. Extraia o .zip em uma pasta.
3. Abra o arquivo `Fuga da Galáxia.exe`.

Funciona no Windows 10 e 11 (64 bits).

## Controles

- Andar: **A / D** ou **setas esquerda/direita**
- Correr: **Shift**
- Pular: **Espaço**
- Subir e descer escadas e cordas: **W / S** ou **setas cima/baixo**
- Pausar: **Esc**

## Capturas de tela

| | |
| --- | --- |
| ![História](Docs/prints/02_historia.png) | ![Fase 1](Docs/prints/03_fase1.png) |
| ![Fase 2](Docs/prints/04_fase2.png) | ![Fase 3](Docs/prints/05_fase3.png) |
| ![Fase 4](Docs/prints/06_fase4.png) | ![Pausa](Docs/prints/07_pausa.png) |
| ![Game Over](Docs/prints/08_gameover.png) | ![Vitória](Docs/prints/09_vitoria.png) |
| ![Créditos](Docs/prints/10_creditos.png) | ![HUD](Docs/prints/13_hud.png) |
| ![Animator do Player](Docs/prints/11_animator.png) | ![Tile Palette](Docs/prints/12_tilepalette.png) |
| ![Inspector do Player](Docs/prints/14_player_inspector.png) | |

## Scripts

Separei os códigos em scripts pequenos, cada um cuidando de uma parte do jogo.

- **Player.cs:** script com as funções para controlar o movimento, pulo, escalada, dano e animações do player
- **GameManager.cs:** guarda todas as informações de vidas, pontos e itens coletados entre as fases
- **Enemy.cs:** script para as funções do slime
- **Bee.cs:** script para as funções da abelha
- **star.cs & Heart.cs:** itens coletáveis e suas devidas funções
- **Key.cs:** chaves e botões que abrem passagens
- **DeathArea.cs:** script que controla os buracos que tiram vida e reiniciam a fase
- **Flag.cs:** script que controla a bandeira que leva o player para a próxima fase
- **CameraFollow.cs:** script para fazer a câmera seguir o jogador
- **MainMenu.cs & PauseMenu.cs:** menu principal e menu de pausa
- **LevelTitle.cs:** script para controlar o nome da fase com fade
- **VictoryScore.cs:** pontuação a ser exibida na cena final

## Créditos

- **Desenvolvimento, programação e fases:** Diego Garcia Olivatto
- **Arte e efeitos sonoros:** New Platformer Pack, de Kenney, licença CC0. Link: https://kenney.nl/assets/new-platformer-pack
- **Músicas:** Chiptune Adventures, de Juhani Junkala, licença CC0. Link: https://opengameart.org/node/74001
- **Base do código:** exemplos das Unidades 3 e 4 da disciplina, que fui ampliando ao longo do projeto
