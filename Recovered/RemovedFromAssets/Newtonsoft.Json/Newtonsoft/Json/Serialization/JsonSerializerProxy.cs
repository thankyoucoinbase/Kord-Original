using System;
using System.Collections;
using System.Globalization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;

namespace Newtonsoft.Json.Serialization
{
	internal class JsonSerializerProxy : JsonSerializer
	{
		private readonly JsonSerializerInternalReader? _serializerReader;

		private readonly JsonSerializerInternalWriter? _serializerWriter;

		internal readonly JsonSerializer _serializer;

		public override IReferenceResolver? ReferenceResolver
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override ITraceWriter? TraceWriter
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override IEqualityComparer? EqualityComparer
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override JsonConverterCollection Converters => null;

		public override DefaultValueHandling DefaultValueHandling
		{
			get
			{
				return DefaultValueHandling.Include;
			}
			set
			{
			}
		}

		public override IContractResolver ContractResolver
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override MissingMemberHandling MissingMemberHandling
		{
			get
			{
				return MissingMemberHandling.Ignore;
			}
			set
			{
			}
		}

		public override NullValueHandling NullValueHandling
		{
			get
			{
				return NullValueHandling.Include;
			}
			set
			{
			}
		}

		public override ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				return ObjectCreationHandling.Auto;
			}
			set
			{
			}
		}

		public override ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				return ReferenceLoopHandling.Error;
			}
			set
			{
			}
		}

		public override PreserveReferencesHandling PreserveReferencesHandling
		{
			get
			{
				return PreserveReferencesHandling.None;
			}
			set
			{
			}
		}

		public override TypeNameHandling TypeNameHandling
		{
			get
			{
				return TypeNameHandling.None;
			}
			set
			{
			}
		}

		public override MetadataPropertyHandling MetadataPropertyHandling
		{
			get
			{
				return MetadataPropertyHandling.Default;
			}
			set
			{
			}
		}

		[Obsolete("TypeNameAssemblyFormat is obsolete. Use TypeNameAssemblyFormatHandling instead.")]
		public override FormatterAssemblyStyle TypeNameAssemblyFormat
		{
			get
			{
				return FormatterAssemblyStyle.Simple;
			}
			set
			{
			}
		}

		public override TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			get
			{
				return TypeNameAssemblyFormatHandling.Simple;
			}
			set
			{
			}
		}

		public override ConstructorHandling ConstructorHandling
		{
			get
			{
				return ConstructorHandling.Default;
			}
			set
			{
			}
		}

		[Obsolete("Binder is obsolete. Use SerializationBinder instead.")]
		public override SerializationBinder Binder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override ISerializationBinder SerializationBinder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override StreamingContext Context
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public override Formatting Formatting
		{
			get
			{
				return Formatting.None;
			}
			set
			{
			}
		}

		public override DateFormatHandling DateFormatHandling
		{
			get
			{
				return DateFormatHandling.IsoDateFormat;
			}
			set
			{
			}
		}

		public override DateTimeZoneHandling DateTimeZoneHandling
		{
			get
			{
				return DateTimeZoneHandling.Local;
			}
			set
			{
			}
		}

		public override DateParseHandling DateParseHandling
		{
			get
			{
				return DateParseHandling.None;
			}
			set
			{
			}
		}

		public override FloatFormatHandling FloatFormatHandling
		{
			get
			{
				return FloatFormatHandling.String;
			}
			set
			{
			}
		}

		public override FloatParseHandling FloatParseHandling
		{
			get
			{
				return FloatParseHandling.Double;
			}
			set
			{
			}
		}

		public override StringEscapeHandling StringEscapeHandling
		{
			get
			{
				return StringEscapeHandling.Default;
			}
			set
			{
			}
		}

		public override string DateFormatString
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override CultureInfo Culture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override int? MaxDepth
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override bool CheckAdditionalContent
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override event EventHandler<ErrorEventArgs>? Error
		{
			add
			{
			}
			remove
			{
			}
		}

		internal JsonSerializerInternalBase GetInternalSerializer()
		{
			return null;
		}

		public JsonSerializerProxy(JsonSerializerInternalReader serializerReader)
		{
		}

		public JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter)
		{
		}

		internal override object? DeserializeInternal(JsonReader reader, Type? objectType)
		{
			return null;
		}

		internal override void PopulateInternal(JsonReader reader, object target)
		{
		}

		internal override void SerializeInternal(JsonWriter jsonWriter, object? value, Type? rootType)
		{
		}
	}
}
