using System;
using System.IO;
using System.ComponentModel;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using ChargeBee.Internal;
using ChargeBee.Api;
using ChargeBee.Models.Enums;
using ChargeBee.Filters.Enums;

namespace ChargeBee.Models
{

    public class ValueSchema : Resource 
    {
    
        public ValueSchema() { }

        public ValueSchema(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                JObj = JToken.Parse(reader.ReadToEnd());
                apiVersionCheck (JObj);
            }
        }

        public ValueSchema(TextReader reader)
        {
            JObj = JToken.Parse(reader.ReadToEnd());
            apiVersionCheck (JObj);    
        }

        public ValueSchema(String jsonString)
        {
            JObj = JToken.Parse(jsonString);
            apiVersionCheck (JObj);
        }

        #region Methods
        #endregion
        
        #region Properties
        public TypeEnum ValueSchemaType 
        {
            get { return GetEnum<TypeEnum>("type", true); }
        }
        public long? MinValue 
        {
            get { return GetValue<long?>("min_value", false); }
        }
        public long? MaxValue 
        {
            get { return GetValue<long?>("max_value", false); }
        }
        public int? MinChars 
        {
            get { return GetValue<int?>("min_chars", false); }
        }
        public int? MaxChars 
        {
            get { return GetValue<int?>("max_chars", false); }
        }
        public int? MinSize 
        {
            get { return GetValue<int?>("min_size", false); }
        }
        public int? MaxSize 
        {
            get { return GetValue<int?>("max_size", false); }
        }
        public List<AllowedValue> AllowedValues 
        {
            get { return GetResourceList<AllowedValue>("allowed_values"); }
        }
        public Item Items 
        {
            get { return GetSubResource<Item>("items"); }
        }
        
        #endregion
        


        #region Subclasses

        #endregion
    }
}
