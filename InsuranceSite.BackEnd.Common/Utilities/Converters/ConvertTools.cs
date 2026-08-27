
using System.Collections.Generic;

using System.Linq;

using System.Globalization;
using System.Text;
using System.Data;
using System.ComponentModel;
using InsuranceSite.BackEnd.Common.Messages;

#if (!SQLCLR)
using System.Windows.Input;
#endif

namespace InsuranceSite.BackEnd.Common.Utilities.Converters
{
    public static partial class ConvertTools
    {
        public static string FloatToStr(float value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string ByteArrayToHexString(byte[] data)
        {
            ArgumentNullException.ThrowIfNull(data);
            StringBuilder result = new StringBuilder("0x", data.Length * 4);
            foreach (byte b in data)
                result.Append(b.ToString("X2", CultureInfo.InvariantCulture)); //this is also true
            return result.ToString();
        }

        public static string DataValAsText(object value)
        {
            string result = "";
            if (value != null)
            {
                Type type = value.GetType();
                if (type == typeof(string) || type == typeof(Guid))
                {
                    result = "'" + value!.ToString()!.Replace("'", "''", StringComparison.Ordinal) + "'";
                }
                else if (type == typeof(float)) result = FloatToStr((float)value);
                else if (type == typeof(DateTime)) result = "'" + ((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + "'";
                else if (type == typeof(TimeSpan)) result = "'" + value.ToString() + "'";
                else if (type == typeof(bool)) result = (bool)value == true ? "1" : "0";
                else if (type == typeof(byte[])) result = ByteArrayToHexString((byte[])value)!;
                else result = value.ToString()!;
            }
            else result = "null"!;
            return result;
        }
        public static DbType TypeToDBType(Type type)
        {
            ArgumentNullException.ThrowIfNull(type);
            //remark:Char type has not corresponding type in DBType
            if (type == typeof(char))
                type = typeof(string);
            DbType dbType;
            TypeConverter typeConverter = TypeDescriptor.GetConverter(typeof(DbType));
            dbType = (DbType)typeConverter.ConvertFrom(type.Name)!;
            return dbType;
        }

        public static SqlDbType TypeToSqlDBType(Type type)
        {
            TypeCode typeCode = Type.GetTypeCode(type);
            switch (typeCode)
            {
                case TypeCode.Boolean:
                    return SqlDbType.Bit;
                case TypeCode.Byte:
                    return SqlDbType.TinyInt;
                case TypeCode.Char:
                    return SqlDbType.Char;
                case TypeCode.DateTime:
                    return SqlDbType.DateTime;
                case TypeCode.Decimal:
                    return SqlDbType.Decimal;
                case TypeCode.Double:
                    return SqlDbType.Float;
                case TypeCode.Int16:
                    return SqlDbType.SmallInt;
                case TypeCode.Int32:
                    return SqlDbType.Int;
                case TypeCode.Int64:
                    return SqlDbType.BigInt;
                case TypeCode.Object:
                    return SqlDbType.Variant;
                case TypeCode.String:
                    return SqlDbType.VarChar;
                default:
                    return SqlDbType.VarChar;
            }
        }

        private static readonly Dictionary<Type, NullableConverter> nullableConverters = [];


        public static byte[] FromHexString(string hexString)
        {
            if (string.IsNullOrEmpty(hexString))
                throw new ArgumentNullException(nameof(hexString), CommonMessages.HexStringWasNull);
            if (hexString.Length % 2 > 0)
            {
                throw new ArgumentException(CommonMessages.InputLengthMustBeMultipleOf2);
            }

            byte[] bytes = new byte[hexString.Length / 2];

            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = byte.Parse(hexString.AsSpan(i * 2, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
            }

            return bytes;
        }

        public static string ToHexString(byte[] bytes)
        {
            return string.Join("", bytes.Select(b => b.ToString("X2", CultureInfo.InvariantCulture)));
        }

    }
}
