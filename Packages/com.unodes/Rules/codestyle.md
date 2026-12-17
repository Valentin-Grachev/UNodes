# Правила C# для нейросети в проекте UNodes

Применяй эти правила при написании, изменении и ревью C#-кода в UNodes.

## Поля и свойства классов

- Именуй обычные `private`-поля в `camelCase` с префиксом `_`, например `_progress`.
- Именуй обычные `protected`-поля в `camelCase` без префикса, например `iconImage`.
- Для публичного доступа в классах используй свойства в `PascalCase`, например `public int CurrentLevel { get; private set; }`. Не объявляй публичные поля классов.

## Постфиксы полей

Для полей нестандартных типов добавляй постфикс, который отражает тип поля. Используй приведённые соответствия, а для остальных нестандартных типов следуй той же логике. Поля простых типов и поля с типами View именуй без постфикса типа.

| Тип | Постфикс | Пример |
| --- | --- | --- |
| `Image` | `Image` | `private Image _itemIconImage;` |
| `TextMeshProUGUI` | `Text` | `private TextMeshProUGUI _playerNameText;` |
| `Button` | `Button` | `private Button _applyButton;` |
| `GameObject` | `Object` | `private GameObject _adIconObject;` |
| `VictoryScreenView` и другие типы View | Нет | `private VictoryScreenView _victoryScreen;` |
| `string`, `int`, `float` и другие простые типы | Нет | `private int _levelCounter;` |

## Сериализация

- Для сериализуемого приватного поля используй `[SerializeField] private int _serializableValue;`.
- Для сериализуемого публичного автосвойства укажи цель атрибута `field`, например `[field: SerializeField] public int SerializableMaxHealth { get; private set; }`.

## Константы

Именуй константы в `UPPER_SNAKE_CASE`. Для значений, допустимых в `const`, используй `const`. Для константных значений структур и классов, которые нельзя объявить через `const`, используй `readonly` и сохраняй этот же стиль именования.

```csharp
private const float DURATION = 2f;
private readonly Color DEFAULT_COLOR = new Color(0.5f, 0.5f, 0.5f, 1f);
```

## События

- Заканчивай имя события английским причастием прошедшего времени, обозначающим завершённое действие, например `OnCoinsEarned` или `OnMessageSent`.
- Для события без параметров используй `Action`. Для события с параметрами объявляй именованный делегат. Не используй `Action<T>` для событий с параметрами.
- Отписывайся от событий в `OnDisable` только в классах View с методами `OnEnable` и `OnDisable`. В контроллерах допускается подписка без отписки.

```csharp
public event Action OnCoinsEarned;
public event Action OnMessageSent;

public delegate void OnMessageEvent(string message);
public event OnMessageEvent OnMessageReceived;

public delegate void OnLevelEvent(int level);
public event OnLevelEvent OnLevelCompleted;
public event OnLevelEvent OnLevelFailed;
```

## Структуры

- Используй структуры для хранения и передачи сгруппированных данных.
- Объявляй поля структур публичными и именуй их в `camelCase` без префикса.
- Добавляй в структуру логику только в редких случаях и ограничивай её простыми операциями получения данных.
- Если тип используется только внутри одного класса, объявляй его внутри этого класса с модификатором `private`.

```csharp
public struct ExampleStruct
{
    public int id;
    public string name;
}
```
