# Архітектура


`RunState`, `LevelManager` і `Motion` працюють зі звичайними типами C#. Проєкт `Verification` компілює ті самі вихідні файли. Unity-компоненти опрацьовують ввід, контакти, стан камери, світло, звук та інтерфейс. `VisualLibrary` — ScriptableObject, через який сцена отримує згенеровані спрайти, матеріали та префаби.

```mermaid
classDiagram
    GameManager --> RunState
    GameManager --> LevelManager
    GameManager --> CameraController
    GameManager --> AudioManager
    GameManager --> SaveManager
    GameManager --> VisualLibrary
    RunState *-- TimerController
    RunState *-- PlayerHealth
    PlayerController --> Motion
    Motion --> LevelManager
    KeyController --> RunState
    DoorController --> RunState
    TrapController --> RunState
    UIManager --> GameManager
    UIManager --> SettingsManager
    UIManager --> LocalizationManager
```

`LevelManager` прокладає проходи за допомогою пошуку в глибину. Деякі перегородки відкриваються, утворюючи цикли. Пошук у ширину обчислює відстані до ключа й брами. Обидві частини маршруту резервуються перед розміщенням пасток. Брама процедурного рівня розташована в тупику, тому до отримання ключа вона не перекриває транзит.

`Motion` перевіряє коло персонажа відносно клітин. Переміщення розбите на короткі відрізки з перевіркою кожної осі, тому гравець ковзає вздовж стін. Для стін також генерується TilemapCollider2D, який видно в редакторі. Пастки рухаються між сусідніми клітинами й перевіряють дистанцію.

`SaveManager` і `SettingsManager` використовують локальні PlayerPrefs. Під час успішного виходу гра записує найкращий час, найбільшу кількість зірок та найвищий відкритий рівень. Під час зміни налаштування гра зберігає нове значення.

`MazeEscapeBuilder` генерує сцену запуску, сцени для перегляду планів, префаби об’єктів і 2D URP. У грі Tilemap та об’єкти створюються з тих самих планів. Рух плаща, ключа, пасток, брами та камери обчислюється кодом.
