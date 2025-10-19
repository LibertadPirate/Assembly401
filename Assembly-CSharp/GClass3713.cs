using System;
using UnityEngine;

// Token: 0x02001CE5 RID: 7397
public abstract class GClass3713
{
	// Token: 0x0600E256 RID: 57942 RVA: 0x0020E8D8 File Offset: 0x0020CAD8
	public static void SetRequestHandler(GClass3713.GDelegate82 requestHandler)
	{
		GClass3713.Gdelegate82_0 = requestHandler;
	}

	// Token: 0x0600E257 RID: 57943 RVA: 0x0059DED8 File Offset: 0x0059C0D8
	public static void ValidateOnDuplicateOrPaste<T>(T mapEditable) where T : MonoBehaviour, GInterface468
	{
		if (Event.current != null)
		{
			if (Event.current.type == EventType.ExecuteCommand)
			{
				if (Application.isPlaying)
				{
					return;
				}
				if (Event.current.commandName == "Duplicate" || Event.current.commandName == "Paste")
				{
					GClass3713.smethod_0(mapEditable);
				}
				return;
			}
		}
	}

	// Token: 0x0600E258 RID: 57944 RVA: 0x0020E8E0 File Offset: 0x0020CAE0
	public static void smethod_0(GInterface468 mapEditable)
	{
		GClass3713.Gdelegate82_0(mapEditable);
	}

	// Token: 0x0400AB09 RID: 43785
	[NonSerialized]
	public static GClass3713.GDelegate82 Gdelegate82_0;

	// Token: 0x0200335A RID: 13146
	// (Invoke) Token: 0x060147EC RID: 83948
	public delegate void GDelegate82(GInterface468 mapEditable);
}
