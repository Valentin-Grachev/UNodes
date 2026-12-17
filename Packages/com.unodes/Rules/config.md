# Создание и использование конфигов UNodes

Применяй эти правила к конфигам на базе `ResourceConfig<T>`.

## Класс и ресурс

- Добавь `using UNodes;`. Объяви класс с суффиксом `Config` в одноимённом файле и укажи сам класс как параметр `ResourceConfig<T>`, например `SkinsConfig : ResourceConfig<SkinsConfig>`.
- Добавь `CreateAssetMenu`, чтобы конфиг можно было создать из меню Unity. Указывай в `fileName` имя ресурса без расширения, например `[CreateAssetMenu(menuName = "Configs/Skins", fileName = "Skins")]`.
- Сохраняй `.asset` непосредственно в папке `Resources` своего проекта, например `Assets/_Project/Resources/Skins.asset`.
- Согласуй имя файла `.asset` с именем, которое вычисляет UNodes. `ResourceConfig<T>` удаляет все вхождения `Config` из имени типа и передаёт результат в `Resources.Load<T>`. Например, для `ShopConfig` путь загрузки — `Shop`. При переименовании класса проверь `fileName`, имя ресурса и путь загрузки.

## Данные и доступ

- Храни настройки и каталоги в сериализуемых полях конфига и заполняй их в инспекторе. Для простого значения, которое читают напрямую, используй автосвойство с `[field: SerializeField]` и закрытым сеттером.
- Группируй данные одной записи во вложенной структуре `[Serializable] private struct`, если она нужна только внутри конфига. Для списка записей используй приватное поле с `[SerializeField]`.
- Давай доступ к данным через свойства и методы по смыслу, например `StartSkinId`, `GetSkinSprite(skinId)` или `GetProductRewards(productKey)`. Возвращай из методов отдельное значение, представление коллекции для чтения или новый список.
- Читай конфиг из контроллеров, View и кода загрузки сохранений через статическое свойство `ИмяКонфига.Config`. Для нескольких обращений в одном методе можно сохранить его в локальной переменной `config`.
- Используй встроенную загрузку `ResourceConfig<T>`. При первом обращении `Config` загружает ресурс и кэширует найденный экземпляр. Конфиг доступен вне зависимости от регистрации контроллеров в `Bootstrap.Run`. Если ресурс отсутствует или имеет неверный тип, `Config` вернёт `null`.
- Храни состояние игрока и результаты покупок в контроллерах и данных сохранения `SaveData`. Используй конфиг как источник настроек.

## Пример

Объявление конфига `SkinsConfig.cs`.

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;
using UNodes;

[CreateAssetMenu(menuName = "Configs/Skins", fileName = "Skins")]
public class SkinsConfig : ResourceConfig<SkinsConfig>
{
    [Serializable]
    private struct SkinData
    {
        public string skinId;
        public Sprite sprite;
    }

    [field: SerializeField] public string StartSkinId { get; private set; }
    [SerializeField] private List<SkinData> _skins;

    public Sprite GetSkinSprite(string skinId)
        => _skins.FindOrException(data => data.skinId == skinId).sprite;
}
```

Создай `Skins.asset` через `Assets → Create → Configs → Skins`, помести его в папку `Resources` и заполни данные в инспекторе. Если ресурс уже есть в проекте, используй его.

```csharp
var config = SkinsConfig.Config;
string skinId = config.StartSkinId;
Sprite skinSprite = config.GetSkinSprite(skinId);
```
