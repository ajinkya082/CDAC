using System.Reflection;

namespace _29Demo_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\28Demo_MyLib\bin\Debug\net10.0\28Demo_MyLib.dll";
            Assembly ass = Assembly.LoadFrom(path);

            Type[] allTypes = ass.GetTypes();

            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];

                object dynamicallyCreatedObject= ass.CreateInstance(type.FullName);
                //Console.WriteLine(type.Namespace);
                //Console.WriteLine(type.Name);
                MethodInfo[] allMethods = type.GetMethods();
                for (int j = 0; j < allMethods.Length; j++)
                {
                    string methodsignature = "";

                    MethodInfo method = allMethods[j];
                    methodsignature = methodsignature + method.ReturnType.ToString() + " " + method.Name + "(";

                    ParameterInfo[] allParameter = method.GetParameters();

                    for (int k = 0; k < allParameter.Length; k++)
                    {
                        ParameterInfo parameter = allParameter[k];
                        methodsignature = methodsignature + parameter.ParameterType.ToString() + ",";

                    }

                    object[] inputValues = new object[allParameter.Length];

                    for(int v = 0; v < inputValues.Length; v++)
                    {
                        ParameterInfo currentParameter = allParameter[v];
                        Console.WriteLine($"Enter value for {currentParameter.Name} of type = {currentParameter.ParameterType.ToString()}");

                        inputValues[v] = Convert.ChangeType(Console.ReadLine(), currentParameter.ParameterType);
                    }

                    methodsignature = methodsignature.TrimEnd(',');
                    methodsignature = methodsignature + ")";
                    Console.WriteLine(methodsignature);

                    object? result = type.InvokeMember(
                                           method.Name,
                                           BindingFlags.Public |
                                           BindingFlags.Instance |
                                           BindingFlags.InvokeMethod,
                                           null,
                                           dynamicallyCreatedObject,
                                           inputValues
                                           //new object[] {30,20}
                                                    );
                    Console.WriteLine($"Result = {result}");
                }

            }
        }
    }
}
