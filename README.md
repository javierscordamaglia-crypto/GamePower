# EcoSync - Progetto Unity 6.3

## 📁 Struttura del Progetto

```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs          # Singleton gestione bonus moltiplicatori
│   │   ├── WorldClock.cs           # Singleton ciclo giorni (1-9)
│   │   └── UIManager.cs            # Singleton interfaccia utente
│   ├── Player/
│   │   ├── FirstPersonController.cs # Movimento stile Skyrim/GTA
│   │   ├── PlayerResonance.cs      # Risonanza e stats player
│   │   ├── PlayerInteractor.cs     # Interazione con oggetti (tasto E)
│   │   └── CameraSwitcher.cs       # Toggle FPS/TPS (tasto V)
│   ├── World/
│   │   └── Collectible3D.cs        # Oggetti collezionabili
│   └── Utilities/
│       └── HandSway.cs             # Animazione mani
├── Prefabs/
│   ├── Player.prefab
│   └── Collectible_Crystal.prefab
├── Materials/
│   ├── Ground.mat                  # Terreno verde
│   ├── Crystal_Normal.mat          # Cristallo blu (non sync)
│   └── Crystal_Sync.mat            # Cristallo oro (sync)
└── Scenes/
    └── MainScene.unity
```

## ⚙️ CONFIGURAZIONE UNITY

### 1. Creare GameObject "Player"

1. Crea un GameObject vuoto chiamato `Player`
2. Aggiungi i seguenti componenti:

#### CharacterController
- **Radius**: 0.5
- **Height**: 2
- **Center**: (0, 1, 0)

#### FirstPersonController
- **Player Camera**: Assegna la Main Camera (figlio di Player)

#### PlayerResonance
- **Frequency**: Imposta un valore da 1 a 9 (Inspector)
- Lascia default per le stats (Hunger, Thirst, Fatigue, Stress)

#### PlayerInteractor
- **Interact Distance**: 4
- **Interact Layer Mask**: -1 (default)

#### CameraSwitcher
- **Player Camera**: Assegna la Main Camera
- **Hands**: Assegna il GameObject "Hands" (vedi sotto)
- **FPS Offset**: (0, 1.6, 0)
- **TPS Offset**: (0, 2.5, -4)
- **Transition Speed**: 5
- **Orbit Yaw**: 0
- **Orbit Pitch**: 10
- **Orbit Radius**: 4.5

### 2. Configurare Main Camera

1. Crea un figlio di `Player` chiamato `Main Camera`
2. Imposta **Position**: (0, 0, 0)
3. Imposta **Tag**: "MainCamera"
4. Assicurati che sia l'unica camera con tag "MainCamera"

### 3. Creare GameObject "Hands"

1. Crea un figlio di `Main Camera` chiamato `Hands`
2. Aggiungi lo script **HandSway**
3. Configura le braccia (opzionale per visual):
   - Crea `LeftArm` come figlio di Hands (Cylinder, scala 0.1, 0.3, 0.1)
   - Crea `RightArm` come figlio di Hands (Cylinder, scala 0.1, 0.3, 0.1)
   - Posiziona LeftArm a (-0.3, -0.2, 0.5)
   - Posiziona RightArm a (0.3, -0.2, 0.5)
   - **Rimuovi eventuali Collider dai Cylinder**

### 4. Creare GameObject "WorldClock"

1. Crea un GameObject vuoto chiamato `WorldClock`
2. Aggiungi lo script **WorldClock**
3. **Day Duration Seconds**: 300 (5 minuti)

### 5. Creare GameObject "GameSystem"

1. Crea un GameObject vuoto chiamato `GameSystem`
2. Aggiungi lo script **GameManager**

### 6. Configurare UI (Canvas)

1. Crea un Canvas (`GameObject > UI > Canvas`)
2. Imposta **Canvas Scaler**:
   - UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920 x 1080
3. Crea 4 TextMeshProUGUI come figli del Canvas:

#### dayInfoText
- Posizione: (-800, 500, 0)
- Testo iniziale: "Giorno: X/9"
- Font Size: 24
- Colore: Bianco

#### playerFreqText
- Posizione: (-800, 460, 0)
- Testo iniziale: "Frequenza: X"
- Font Size: 24
- Colore: Bianco

#### syncText
- Posizione: (-800, 420, 0)
- Testo iniziale: "NON SYNC"
- Font Size: 28
- Colore: Rosso (cambia a verde se sync)

#### collectFeedbackText
- Posizione: (0, 0, 0) - Centro schermo
- Allineamento: Centro
- Font Size: 32
- Colore: Bianco (o giallo per bonus)

4. Sul GameObject Canvas, aggiungi lo script **UIManager**
5. Assegna i riferimenti TextMeshProUGUI nell'Inspector

### 7. Creare Terreno (Ground)

1. Crea un Plane (`GameObject > 3D Object > Plane`)
2. Rinomina in `Ground`
3. Imposta **Scale**: (10, 1, 10)
4. Crea un Material con lo script `Ground.mat` dalla cartella Materials
5. Assegna il materiale al Plane

### 8. Creare Collectible (Cristallo)

1. Crea una Capsule o Cilindro (`GameObject > 3D Object > Capsule`)
2. Rinomina in `Collectible_Crystal`
3. Aggiungi lo script **Collectible3D**
4. Configura:
   - **Resource Name**: "Cristallo"
   - **Base Amount**: 10
   - **Normal Material**: Crystal_Normal.mat
   - **Sync Material**: Crystal_Sync.mat
5. Rimuovi il Collider se non necessario (opzionale)
6. Posiziona a (0, 1, 5) per test

### 9. Salvare come Prefab (Opzionale)

#### Player.prefab
1. Seleziona il GameObject `Player`
2. Trascina nella cartella `Prefabs`
3. Unity creerà il prefab

#### Collectible_Crystal.prefab
1. Seleziona il GameObject `Collectible_Crystal`
2. Trascina nella cartella `Prefabs`

## 🎮 CONTROLLI DI GIOCO

| Tasto | Azione |
|-------|--------|
| W/A/S/D | Movimento relativo alla direzione del player |
| Mouse Orizzontale | Ruota il personaggio (asse Y) |
| Mouse Verticale | Guarda su/giù (camera locale) |
| Spazio | Salto |
| Left Shift | Corsa |
| V | Toggle camera FPS ↔ TPS |
| E | Interagisci/Raccogli oggetti (distanza 4m) |

## 🔧 MECCANICHE PRINCIPALI

### Movimento (Skyrim/GTA Style)
- Il mouse orizzontale ruota l'intero personaggio, non solo la camera
- WASD muove il player relativo alla sua direzione (transform.forward/right)
- Funziona identico in prima e terza persona

### Camera System
- **FPS**: Camera a (0, 1.6, 0) locale al player
- **TPS**: Camera orbita dietro al player con LookAt sul busto
- Transizione fluida con Lerp
- Mani sempre visibili in entrambe le modalità

### Resonance System
- **PlayerResonance.Frequency**: Valore 1-9 impostato nell'Inspector
- **WorldClock.CurrentDay**: Ciclo automatico 1-9 ogni 5 minuti
- **Sync**: Attivo quando Frequency == CurrentDay
- **Bonus**: x2 risorse se in sync, x1 altrimenti

### Collectibles
- Cristallo ruota su se stesso
- Cambia colore/material se player è in sync (blu → oro)
- Raccogli con tasto E (raycast da centro schermo, 4m)
- Feedback UI con testo temporaneo e colore (giallo per bonus)

## ✅ TEST DI FUNZIONALITÀ

Dopo aver configurato tutto:

1. **Play** → Muovi il mouse: il personaggio ruota sull'asse Y
2. **WASD** → Il player si muove nella direzione corretta
3. **Spazio** → Salto con gravità funzionante
4. **V** → La camera transita fluidamente tra FPS e TPS
5. **Mani** → Visibili in entrambe le modalità
6. **Avvicinati al cristallo + E** → Raccolta con feedback UI
7. **Imposta Frequency = CurrentDay** → Bonus x2 e cristallo dorato

## 📝 NOTE TECNICHE

- Tutti gli script usano `FindFirstObjectByType<T>()` per riferimenti runtime
- I Singleton controllano `Instance != null && Instance != this` in Awake()
- `IsInSync` è una proprietà bool in PlayerResonance (usare SENZA parentesi)
- Codice formattato con 4 spazi, no tab
- Compatibile con Unity 6.3

## 🚀 PRIMO AVVIO RAPIDO

1. Apri Unity Hub
2. Crea nuovo progetto 3D (Unity 6.3)
3. Importa tutti i file da questa cartella in Assets/
4. Segui la configurazione sopra
5. Premi Play!

Buon divertimento con EcoSync! 🎮
