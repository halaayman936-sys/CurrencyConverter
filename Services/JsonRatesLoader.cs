using CurrencyConverter.Interfaces;
using CurrencyConverter.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace CurrencyConverter.Services
{
    public class JsonRatesLoader : IRatesLoader
    {
        public DailyRates Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("مسار الملف غير صالح.");

            string json = File.ReadAllText(path);

            JObject obj;

            try
            {
                using (var sr = new StringReader(json))
                using (var reader = new JsonTextReader(sr))
                {
                    reader.DateParseHandling = DateParseHandling.None;
                    reader.FloatParseHandling = FloatParseHandling.Decimal;

                    obj = JObject.Load(reader);

                    if (reader.Read())
                        throw new FormatException(
                            "يوجد محتوى إضافي غير صالح بعد بيانات JSON.");
                }
            }
            catch (JsonException)
            {
                throw new FormatException("الملف ليس JSON صالحاً.");
            }

            JToken dateToken = obj["date"];

            if (dateToken == null ||
                dateToken.Type != JTokenType.String)
                throw new FormatException("حقل التاريخ مفقود أو غير صالح.");

            DateTime date;

            if (!DateTime.TryParseExact(
                dateToken.Value<string>(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
            {
                throw new FormatException(
                    "التاريخ غير صالح (المطلوب yyyy-MM-dd).");
            }

            JToken baseToken = obj["base"];

            if (baseToken == null ||
                baseToken.Type != JTokenType.String ||
                baseToken.Value<string>() != "USD")
            {
                throw new FormatException(
                    "العملة المرجعية يجب أن تكون USD.");
            }

            JObject ratesObj = obj["rates"] as JObject;

            if (ratesObj == null || ratesObj.Count == 0)
                throw new FormatException(
                    "لا توجد أسعار صحيحة في الملف.");

            var rates = new Dictionary<string, decimal>();

            foreach (var p in ratesObj.Properties())
            {
                string code = p.Name.Trim().ToUpperInvariant();

                if (string.IsNullOrWhiteSpace(code))
                    throw new FormatException(
                        "يوجد رمز عملة فارغ.");

                if (rates.ContainsKey(code))
                    throw new FormatException(
                        "رمز العملة مكرر: " + code);

                if (p.Value.Type != JTokenType.Integer &&
                    p.Value.Type != JTokenType.Float)
                {
                    throw new FormatException(
                        "سعر غير رقمي للعملة " + code);
                }

                decimal value;

                try
                {
                    value = p.Value.Value<decimal>();
                }
                catch (OverflowException)
                {
                    throw new FormatException(
                        "قيمة السعر غير صالحة للعملة " + code);
                }

                if (value <= 0m)
                    throw new FormatException(
                        "السعر يجب أن يكون موجباً: " + code);

                rates.Add(code, value);
            }

            if (!rates.ContainsKey("USD") ||
                rates["USD"] != 1m)
            {
                throw new FormatException(
                    "يجب أن يكون سعر USD يساوي 1.");
            }

            return new DailyRates(date, "USD", rates);
        }
    }
}