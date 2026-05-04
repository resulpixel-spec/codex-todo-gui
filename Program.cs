using Microsoft.Extensions.DependencyInjection;
using TodoApp;

var services = new ServiceCollection()
    .AddSingleton<ITaskRepository, JsonTaskRepository>()
    .AddSingleton<ITaskService, TaskService>()
    .AddTransient<MainForm>()
    .BuildServiceProvider();

Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
Application.Run(services.GetRequiredService<MainForm>());
