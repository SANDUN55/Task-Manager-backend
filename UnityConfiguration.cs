using TaskManagerApi.Data;
using System.Web.Http;
using Unity;

namespace TaskManagerApi
{
    public static class UnityConfigaration
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();
            container.RegisterType<MongoDbContext>();
            container.RegisterType<ITaskRepository, TaskRepository>();
            container.RegisterType<INoteRepository, NoteRepository>();
            GlobalConfiguration.Configuration.DependencyResolver = new Unity.WebApi.UnityDependencyResolver(container);
        }
    }
}