# Облачная Android-сборка для `Magral/pirat`

Проект настроен под Unity `6000.3.31f1` и Android ARM64. Сцена `ShipPrototype` создаётся Editor-скриптом при первом вызове меню или перед сборкой, затем добавляется в Build Settings.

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
