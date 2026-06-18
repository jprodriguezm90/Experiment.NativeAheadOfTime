using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

var serviceCollection = new ServiceCollection();

serviceCollection.AddTransient<HelloWorldService>();

RegisterFormatters(serviceCollection);

using var serviceProvider = serviceCollection.BuildServiceProvider();

var helloWorldService = serviceProvider.GetRequiredService<HelloWorldService>();

helloWorldService.DoIt();

//If we enable PublishAot there are two ways to make the reflection process grabs the implementations, 
//1. Add the next line of code in the method that is going to register de reflection when is enabled in the project file
//[DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(ShoutingGreetingFormatter))]
//2. Add the implementation class in the list when the <TrimMode>partial</TrimMode> is enabled in the project file
/* EX:
 * <ItemGroup>
		<TrimmerRootAssembly Include="Experiment.NativeAheadOfTime" />
	</ItemGroup>
 */
void RegisterFormatters(IServiceCollection serviceCollection)
{
    var formatterType = typeof(IGreetingFormatter);

    foreach (var implementationType in Assembly.GetExecutingAssembly().DefinedTypes
                 .Where(type => !type.IsAbstract && !type.IsInterface && formatterType.IsAssignableFrom(type)))
    {
        serviceCollection.AddTransient(formatterType, implementationType.AsType());
    }
}