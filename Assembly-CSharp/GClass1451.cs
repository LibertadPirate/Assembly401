using System;
using System.IO;

// Token: 0x02000D70 RID: 3440
public abstract class GClass1451
{
	// Token: 0x0600699E RID: 27038 RVA: 0x0042A82C File Offset: 0x00428A2C
	public static void SerializeNode(BinaryWriter writer, GClass1448 node)
	{
		writer.Write((byte)node.NodeType);
		node.Serialize(writer);
		writer.Write(node.Childs.Count);
		for (int i = 0; i < node.Childs.Count; i++)
		{
			GClass1451.SerializeNode(writer, node.Childs[i]);
		}
	}

	// Token: 0x0600699F RID: 27039 RVA: 0x0042A888 File Offset: 0x00428A88
	public static GClass1448 DeserializeNode(BinaryReader reader, GInterface135 paramsKeeper)
	{
		GClass1448 gclass = GClass1451.smethod_0((GClass1448.EComputedNodeType)reader.ReadByte(), paramsKeeper);
		gclass.Deserialize(reader);
		int num = reader.ReadInt32();
		gclass.Childs.Clear();
		for (int i = 0; i < num; i++)
		{
			gclass.Childs.Add(GClass1451.DeserializeNode(reader, paramsKeeper));
		}
		gclass.ChildrensInitialized();
		return gclass;
	}

	// Token: 0x060069A0 RID: 27040 RVA: 0x001BE67D File Offset: 0x001BC87D
	public static GClass1448 smethod_0(GClass1448.EComputedNodeType nodeType, GInterface135 paramsKeeper)
	{
		if (nodeType == GClass1448.EComputedNodeType.Clip)
		{
			return new GClass1449(paramsKeeper);
		}
		if (nodeType != GClass1448.EComputedNodeType.Tree)
		{
			return null;
		}
		return new GClass1450(paramsKeeper);
	}
}
