using System;
using System.Collections.Generic;
using EFT.Game.Spawning;

// Token: 0x02001BD3 RID: 7123
public class GClass1869 : GClass1867<ISpawnColliderParams, string>
{
	// Token: 0x0600D7F4 RID: 55284 RVA: 0x00207104 File Offset: 0x00205304
	public override string TypeToKey(Type serializedType)
	{
		if (!this.List_0.Contains(serializedType))
		{
			throw new Exception("Unknown json SpawnColliderParams type: " + ((serializedType != null) ? serializedType.ToString() : null));
		}
		return serializedType.Name;
	}

	// Token: 0x0600D7F5 RID: 55285 RVA: 0x00577DB4 File Offset: 0x00575FB4
	public override Type KeyToType(string serializedType)
	{
		foreach (Type type in this.List_0)
		{
			if (type.Name == serializedType)
			{
				return type;
			}
		}
		throw new Exception("Unknown json SpawnColliderParams type key: " + serializedType + ". TypeString: " + serializedType);
	}

	// Token: 0x0400A5B7 RID: 42423
	[NonSerialized]
	public List<Type> List_0 = new List<Type>
	{
		typeof(SpawnBoxParams),
		typeof(SpawnSphereParams)
	};
}
