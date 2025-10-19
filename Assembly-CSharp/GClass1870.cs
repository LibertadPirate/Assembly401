using System;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001C76 RID: 7286
public class GClass1870 : GClass1867<GClass3672, string>
{
	// Token: 0x0600DC8B RID: 56459 RVA: 0x00209E21 File Offset: 0x00208021
	public override string TypeToKey(Type serializedType)
	{
		return "5cbdb4a2e2b501000d352ae2";
	}

	// Token: 0x0600DC8C RID: 56460 RVA: 0x005848E0 File Offset: 0x00582AE0
	public override Type KeyToType(string serializedType)
	{
		Type result = null;
		switch (this._type)
		{
		case NodeType.Item:
			if (!TemplateIdToObjectMappingsClass.CustomizationTypeTable.TryGetValue(serializedType, out result))
			{
				throw new Exception("No C# type for taxonomy item with id " + serializedType + " found. Item name: " + this._name);
			}
			break;
		case NodeType.Preset:
			break;
		case NodeType.Node:
			if (!TemplateIdToObjectMappingsClass.CustomizationTypeTable.TryGetValue(this._id, out result))
			{
				throw new Exception("No C# type for taxonomy node with id " + this._id + " found. Node name: " + this._name);
			}
			break;
		default:
			throw new ArgumentException("_type has unexpected value: " + this._type.ToString());
		}
		return result;
	}

	// Token: 0x0600DC8D RID: 56461 RVA: 0x00209E28 File Offset: 0x00208028
	public override GClass3672 Deserialize(JsonReader reader, Type objectType, JsonSerializer serializer)
	{
		GClass3672 gclass = base.Deserialize(reader, objectType, serializer);
		gclass.Id = this._id;
		gclass.Name = this._name;
		gclass.Parent = this._parent;
		gclass._type = this._type;
		return gclass;
	}

	// Token: 0x0400A80A RID: 43018
	public MongoID _id;

	// Token: 0x0400A80B RID: 43019
	public string _name;

	// Token: 0x0400A80C RID: 43020
	public NodeType _type;
}
