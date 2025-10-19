using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02000FDF RID: 4063
public abstract class GClass1867<T, U>
{
	// Token: 0x06007DC5 RID: 32197
	public abstract U TypeToKey(Type type);

	// Token: 0x06007DC6 RID: 32198
	public abstract Type KeyToType(U type);

	// Token: 0x06007DC7 RID: 32199 RVA: 0x001CBF2F File Offset: 0x001CA12F
	public virtual T Deserialize(JsonReader reader, Type objectType, JsonSerializer serializer)
	{
		return (T)((object)this._props.ToObject(this.KeyToType(this._parent), serializer));
	}

	// Token: 0x06007DC8 RID: 32200 RVA: 0x001CBF4E File Offset: 0x001CA14E
	public virtual void Serialize(JsonWriter writer, object value, JsonSerializer serializer)
	{
		this._parent = this.TypeToKey(value.GetType());
		this._props = JToken.FromObject(value, serializer);
		serializer.Serialize(writer, this);
	}

	// Token: 0x06007DC9 RID: 32201 RVA: 0x001CBF77 File Offset: 0x001CA177
	public GClass1867()
	{
	}

	// Token: 0x04006AB7 RID: 27319
	public U _parent;

	// Token: 0x04006AB8 RID: 27320
	public JToken _props;
}
