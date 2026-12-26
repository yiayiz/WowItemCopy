using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;

namespace W.Common
{

    public static class ModelConvertHelper<T> where T : new()
    {
        public static IList<T> DataTableToModel(DataTable dt)
        {
            // 定义集合    
            IList<T> ts = new List<T>();

            // 获得此模型的类型   
            Type type = typeof(T);
            string tempName = "";

            foreach (DataRow dr in dt.Rows)
            {
                T t = new T();
                // 获得此模型的公共属性      
                PropertyInfo[] propertys = t.GetType().GetProperties();
                foreach (PropertyInfo pi in propertys)
                {
                    tempName = pi.Name;  // 检查DataTable是否包含此列    

                    if (dt.Columns.Contains(tempName))
                    {
                        // 判断此属性是否有Setter      
                        if (!pi.CanWrite) continue;

                        object value = dr[tempName];
                        if (value != DBNull.Value)
                            pi.SetValue(t, value, null);
                    }
                }
                ts.Add(t);
            }
            return ts;
        }
    }

    public static class ObjectHelper
    {

        /// <summary>
        /// 将当前对象转化为整形
        /// </summary>
        /// <param name="_value"></param>
        /// <param name="failValue">转化失败时的返回值</param>
        /// <returns></returns>
        public static int ToInt(this object _value, int failValue)
        {
            if (_value == null)
                return failValue;
            try
            {
                return Convert.ToInt32(_value);
            }
            catch (Exception)
            {
                return failValue;
            }
        }

        /// <summary>
        /// 将当前对象转化为64位整形
        /// </summary>
        /// <param name="_value"></param>
        /// <param name="failValue">转化失败时的返回值</param>
        /// <returns></returns>
        public static Int64 ToInt64(this object _value, Int64 failValue)
        {
            if (_value == null)
                return failValue;
            try
            {
                return Convert.ToInt64(_value);
            }
            catch (Exception)
            {
                return failValue;
            }
        }

        /// <summary>
        /// 将当前对象转化为短整形
        /// </summary>
        /// <param name="_value"></param>
        /// <param name="failValue">转化失败时的返回值</param>
        /// <returns></returns>
        public static short ToShort(this object _value, short failValue)
        {
            if (_value == null)
                return failValue;
            try
            {
                return short.Parse(_value.ToString());
            }
            catch (Exception)
            {
                return failValue;
            }
        }

        /// <summary>
        /// 将当前对象转化为单精度浮点形
        /// </summary>
        /// <param name="_value"></param>
        /// <param name="failValue">转化失败时的返回值</param>
        /// <returns></returns>
        public static float ToFloat(this object _value, float failValue)
        {
            if (_value == null)
                return failValue;
            try
            {
                return float.Parse(_value.ToString());
            }
            catch (Exception)
            {
                return failValue;
            }
        }

        /// <summary>
        /// 将当前对象转化为双精度浮点形
        /// </summary>
        /// <param name="_value"></param>
        /// <param name="failValue">转化失败时的返回值</param>
        /// <returns></returns>
        public static double ToDouble(this object _value, double failValue)
        {
            if (_value == null)
                return failValue;
            try
            {
                return Convert.ToDouble(_value);
            }
            catch (Exception)
            {
                return failValue;
            }
        }

        /// <summary>
        /// 将当前对象转化为高精度浮点形
        /// </summary>
        /// <param name="_value"></param>
        /// <param name="failValue">转化失败时的返回值</param>
        /// <returns></returns>
        public static decimal ToDecimal(this object _value, decimal failValue)
        {
            if (_value == null)
                return failValue;
            try
            {
                return Convert.ToDecimal(_value);
            }
            catch (Exception)
            {
                return failValue;
            }
        }

        /// <summary>
        /// 将当前对象转化为布尔类形
        /// </summary>
        /// <param name="_value"></param>
        /// <param name="failValue">转化失败时的返回值</param>
        /// <returns></returns>
        public static bool ToBool(this object _value, bool failValue)
        {
            if (_value == null)
                return failValue;
            try
            {
                return Convert.ToBoolean(_value);
            }
            catch (Exception)
            {
                return failValue;
            }
        }

        /// <summary>
        /// 将当前对象转化为日期
        /// </summary>
        /// <param name="_value"></param>
        /// <param name="failValue">转化失败时的返回值</param>
        /// <returns></returns>
        public static DateTime ToDateTime(this object _value, DateTime failValue)
        {
            if (_value == null)
                return failValue;
            try
            {
                return Convert.ToDateTime(_value);
            }
            catch (Exception)
            {
                return failValue;
            }
        }

        /// <summary>
        /// 日期格式化(yyyy-MM-dd)
        /// </summary>
        /// <param name="_value"></param>
        /// <returns></returns>
        public static string DateFormat(this object _value)
        {
            if (_value == null)
                return string.Empty;
            try
            {
                DateTime dt = Convert.ToDateTime(_value);
                if ("1900-01-01".Equals(dt.ToString("yyyy-MM-dd")) || "0001-01-01".Equals(dt.ToString("yyyy-MM-dd")))
                    return string.Empty;
                else
                    return dt.ToString("yyyy-MM-dd");
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 日期时间格式化(yyyy-MM-dd HH:mm:ss)
        /// </summary>
        /// <param name="_value"></param>
        /// <returns></returns>
        public static string DateTimeFormat(this object _value)
        {
            if (_value == null)
                return string.Empty;
            try
            {
                DateTime dt = Convert.ToDateTime(_value);
                if ("1900-01-01".Equals(dt.ToString("yyyy-MM-dd")) || "0001-01-01".Equals(dt.ToString("yyyy-MM-dd")))
                    return string.Empty;
                else
                    return dt.ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        /// <summary>
        /// 日期时间格式化(yyyy-MM-dd HH:mm:ss)
        /// </summary>
        /// <param name="_value"></param>
        /// <returns></returns>
        public static string DateTimeFormat(this object _value, string format)
        {
            if (_value == null)
                return string.Empty;
            try
            {
                DateTime dt = Convert.ToDateTime(_value);
                if ("1900-01-01".Equals(dt.ToString("yyyy-MM-dd")) || "0001-01-01".Equals(dt.ToString("yyyy-MM-dd")))
                    return string.Empty;
                else
                    return dt.ToString(format);
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        ///// <summary>
        ///// 获取url地址当前参数值
        ///// </summary>
        ///// <param name="_value"></param>
        ///// <returns></returns>
        //public static string GetUrlParameterValue(this string _value)
        //{
        //    if (System.Web.HttpContext.Current.Request[_value] == null)
        //        return string.Empty;
        //    else
        //        return System.Web.HttpContext.Current.Request[_value];
        //}

        ///// <summary>
        ///// 获取配置文件设置的参数值
        ///// </summary>
        ///// <param name="keyName">参数名称</param>
        ///// <returns></returns>
        //public static string GetAppSetting(this string keyName)
        //{
        //    try
        //    {
        //        return System.Configuration.ConfigurationManager.AppSettings.Get(keyName);
        //    }
        //    catch (Exception)
        //    {
        //        return string.Empty;
        //    }
        //}

        ///// <summary>
        ///// 获取配置文件的链接字符串值
        ///// </summary>
        ///// <param name="keyName">参数名称</param>
        ///// <returns></returns>
        //public static string GetConnectionString(this string keyName)
        //{
        //    try
        //    {
        //        return System.Configuration.ConfigurationManager.ConnectionStrings[keyName].ConnectionString;
        //    }
        //    catch (Exception)
        //    {
        //        return string.Empty;
        //    }
        //}

        /// <summary>
        /// 字符串隐藏中间部分字符格式化(aa***zz)
        /// </summary>
        /// <param name="_value"></param>
        /// <returns></returns>
        public static string ToStringHideFormat(this string _value)
        {
            if (string.IsNullOrEmpty(_value))
                return "";
            if (_value.Length == 1)
                return _value;
            else if (_value.Length == 2)
                return _value.Substring(0, 1) + "*";
            else if (_value.Length == 3)
                return _value.Substring(0, 1) + "*" + _value.Substring(2, 1);
            else if (_value.Length == 4)
                return _value.Substring(0, 1) + "**" + _value.Substring(3, 1);
            else
                return _value.Substring(0, 2) + "***" + _value.Substring(_value.Length - 2);
        }

        /// <summary>
        /// 手机号码隐藏中间部分字符格式化(130****8888)
        /// </summary>
        /// <param name="_value"></param>
        /// <returns></returns>
        public static string ToMobileHideFormat(this string _value)
        {
            if (string.IsNullOrEmpty(_value))
                return "";
            if (_value.Length == 11)
                return _value.Substring(0, 3) + "****" + _value.Substring(_value.Length - 4);
            else
                return _value;
        }

        /// <summary>
        /// 邮箱隐藏中间部分字符格式化(ab***xy@126.com)
        /// </summary>
        /// <param name="_value"></param>
        /// <returns></returns>
        public static string ToEmailHideFormat(this string _value)
        {
            if (string.IsNullOrEmpty(_value) || (_value.IndexOf("@") == -1))
                return "";
            string name = _value.Split('@')[0];
            string ext = _value.Split('@')[1];
            if (name.Length == 2)
                name = name.Substring(0, 1) + "*";
            else if (name.Length == 3)
                name = name.Substring(0, 1) + "*" + name.Substring(2, 1);
            else if (name.Length == 4)
                name = name.Substring(0, 1) + "**" + name.Substring(3, 1);
            else
                name = name.Substring(0, 2) + "***" + name.Substring(name.Length - 2);
            return name + "@" + ext;
        }

    }
}
