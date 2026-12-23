namespace LinkRouter.Registration;

interface IDefaultBrowserRegistration
{
    void Register();

    void Unregister();

    void OpenDefaultAppsSettings();

    bool IsDefault();
}
