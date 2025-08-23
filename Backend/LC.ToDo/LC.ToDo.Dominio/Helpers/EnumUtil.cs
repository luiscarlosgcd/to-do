namespace LC.ToDo.Dominio.Helpers
{
    public static class EnumUtil
    {
        public static T ConvertirEnum<T>(char? value) where T : struct, Enum){
            if (value is null) throw new ArgumentException($"El valor {value} no es válido dentro de los registrados.");
            else return (T)(object)(int)value;
        }

        public static char ConvertirChar<T>(T enumerable) where T: struct, Enum
        {
            return Convert.ToChar(enumerable);
        }
    }
}
