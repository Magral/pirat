# Облачная Android-сборка для `Magral/pirat`

Проект настроен под Unity `6000.3.31f1` и Android ARM64. Сцена `Assets/Scenes/ShipPrototype.unity` зарегистрирована в EditorBuildSettings.

## Существующая конфигурация

В Unity Build Automation для Magral/pirat проверьте историю заданий и SHA. Для кандидата выберите ветку `release/black-map-0.1.0` или соответствующий коммит после слияния в main. Укажите Android, IL2CPP, ARM64, APK. Проверьте в логе назначенный SHA до диагностики компиляции. Сохраните APK и пройдите [проверку на устройстве](RELEASE.md).

## Локальная сборка

В редакторе с Android Build Support, SDK, NDK и JDK переключите платформу на Android и выберите **Black Map → Build Android APK**. Для командной строки из корня проекта используйте

```sh
Unity -batchmode -quit -projectPath "$PWD" -buildTarget Android -executeMethod PrototypeSetup.BuildAndroid -logFile -
```

Результат при успехе — `Builds/BlackMap.apk`.

## Подключить Unity Build Automation

1. Открыть Unity Dashboard с тем же Unity ID, где будет создана организация/проект.
2. Открыть **DevOps → Build Automation** и создать конфигурацию проекта.
3. В источнике кода выбрать GitHub и репозиторий `Magral/pirat`, ветку `main`.
4. Выбрать Unity `6000.3.31f1` и целевую платформу Android.
5. Собирать APK для проверки на телефоне. Для Google Play позже переключить формат на AAB и настроить ключ подписи в защищённых настройках сервиса.
6. Запустить сборку; после каждого коммита можно включить Auto-build.

Unity Build Automation выполняет сборку в облаке, но само подключение аккаунта и выдача Unity/GitHub доступа выполняются в Unity Dashboard. Не добавляйте пароли, access tokens или keystore в файлы репозитория.

## Если cloud builder просит лицензирование или SDK

Проверить, что конфигурация использует поддерживаемую редакцию Unity и Android SDK, который доступен для `6000.3.31f1`. В проекте задаются application id `com.magral.blackmap`, минимальный Android API 26 и ARM64.

## GitHub Actions

Black Map Android запускает тесты при изменениях игры в main и release/**. Ручной запуск доступен через Actions → Black Map Android → Run workflow. Только зелёная задача apk с архивом BlackMap-<SHA> подтверждает сборку. Статус skipped означает, что APK нет.

Для GameCI нужна разрешённая активация Unity. Вариант с Unity Personal использует секреты репозитория UNITY_LICENSE (содержимое файла лицензии), UNITY_EMAIL и UNITY_PASSWORD. Не публикуйте их в чате, коде или журналах. Включайте только для доверенных веток и с учётом условий лицензирования. При использовании Unity Build Automation достаточно включить Auto-build для main в Unity, личные данные в GitHub для этого не нужны.

Архив содержит тестовый APK и SHA-256. Срок хранения 7 дней. Перед публикацией проверьте подпись, установку и игровой цикл на Android.
