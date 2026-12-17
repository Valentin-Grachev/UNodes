# Создание и использование контроллеров UNodes

- Создавай контроллер как обычный C#-класс с суффиксом `Controller`. Подключай `using UNodes;` и наследуй класс от `Service<T>`, где `T` — сам класс контроллера.
- Передавай зависимости от других контроллеров через конструктор. Сохраняй зависимость в поле `private readonly`, если она нужна за пределами конструктора.
- Регистрируй каждый контроллер один раз в существующем `Bootstrap.Run(Action onCompleted)`, до вызова `onCompleted`. Сначала регистрируй зависимости, затем передавай экземпляры, возвращённые `Register`, в конструкторы контроллеров, которые их используют. Если экземпляр понадобится дальше в `Run`, сохрани его в локальную переменную без суффикса `Controller`.
- Для прямого доступа к контроллеру из другого кода используй `ИмяКонтроллера.Inst` после регистрации. До первой регистрации `Inst` равен `null`.
- Если контроллеру нужен вызов при запуске, на каждом кадре или на каждом физическом шаге, реализуй соответственно `IStartHandler`, `IUpdateHandler` или `IFixedUpdateHandler`. UNodes вызывает эти методы у зарегистрированных контроллеров. `IStartHandler.Start` выполняется после `Startup.OnInitialized`.

## Пример

```csharp
using UNodes;

public class WalletController : Service<WalletController>
{
    public int Coins { get; private set; }

    public void AddCoins(int amount) => Coins += amount;
}

public class RewardsController : Service<RewardsController>
{
    private readonly WalletController _wallet;

    public RewardsController(WalletController wallet) => _wallet = wallet;

    public void GrantReward() => _wallet.AddCoins(10);
}
```

Добавь регистрации в существующий `Bootstrap`.

```csharp
public override void Run(Action onCompleted)
{
    var wallet = WalletController.Register(new());
    RewardsController.Register(new(wallet));
    onCompleted?.Invoke();
}
```

После регистрации получить награду из внешнего кода можно вызовом `RewardsController.Inst.GrantReward()`.
