using System;
using System.Text;
using EFT;
using UnityEngine;

// Token: 0x020003DE RID: 990
public class GClass496 : GClass429
{
	// Token: 0x06002054 RID: 8276 RVA: 0x0018C539 File Offset: 0x0018A739
	public GClass496(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002055 RID: 8277 RVA: 0x002F6B54 File Offset: 0x002F4D54
	public void OnDrawGizmosPrevWay()
	{
		Gizmos.color = Color.magenta;
		Color black = Color.black;
		for (int i = this.Int_1; i < 99; i++)
		{
			GClass496.Struct14 @struct = this.Struct14_0[i];
			Gizmos.color = black;
			Gizmos.DrawLine(@struct.WayPos, this.Struct14_0[i + 1].WayPos);
			Gizmos.DrawWireSphere(@struct.WayPos, 0.01f);
			this.method_0(@struct.Type);
			Gizmos.DrawLine(@struct.Pos, this.Struct14_0[i + 1].Pos);
			Gizmos.DrawWireSphere(@struct.Pos, 0.01f);
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(@struct.StartPos, this.Struct14_0[i + 1].StartPos);
		}
		for (int j = 0; j < this.Int_1 - 1; j++)
		{
			GClass496.Struct14 struct2 = this.Struct14_0[j];
			Gizmos.color = black;
			Gizmos.DrawLine(struct2.WayPos, this.Struct14_0[j + 1].WayPos);
			Gizmos.DrawWireSphere(struct2.WayPos, 0.01f);
			this.method_0(struct2.Type);
			Gizmos.DrawLine(struct2.Pos, this.Struct14_0[j + 1].Pos);
			Gizmos.DrawWireSphere(struct2.Pos, 0.01f);
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(struct2.StartPos, this.Struct14_0[j + 1].StartPos);
		}
	}

	// Token: 0x06002056 RID: 8278 RVA: 0x002F6CF0 File Offset: 0x002F4EF0
	public void CantFindWayErrorTraceLog()
	{
		if (GClass398.Instance.IsTraceEnable())
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = this.Int_1; i < 99; i++)
			{
				Vector3 pos = this.Struct14_0[i].Pos;
				stringBuilder.Append(string.Format("_{0}_", pos));
			}
			for (int j = 0; j < this.Int_1 - 1; j++)
			{
				Vector3 pos2 = this.Struct14_0[j].Pos;
				stringBuilder.Append(string.Format("_{0}_", pos2));
			}
		}
	}

	// Token: 0x06002057 RID: 8279 RVA: 0x002F6D88 File Offset: 0x002F4F88
	public void AddDebugPos(EBotLinkResult debugType, Vector3 startPos, Vector3 realWorldPos, Vector3 originalWayPos)
	{
		if (this.Int_1 >= 100)
		{
			this.Int_1 = 0;
		}
		this.Struct14_0[this.Int_1] = new GClass496.Struct14
		{
			StartPos = startPos,
			Pos = realWorldPos,
			WayPos = originalWayPos,
			Type = debugType
		};
		this.Int_1++;
	}

	// Token: 0x06002058 RID: 8280 RVA: 0x002F6DF0 File Offset: 0x002F4FF0
	public void method_0(EBotLinkResult type)
	{
		Color color = Color.magenta;
		switch (type)
		{
		case EBotLinkResult.complete:
			color = Color.yellow;
			break;
		case EBotLinkResult.fail:
			color = Color.red;
			break;
		case EBotLinkResult.superFail:
			color = Color.white;
			break;
		case EBotLinkResult.extraConnect:
			color = Color.blue;
			break;
		}
		Gizmos.color = color;
	}

	// Token: 0x04001723 RID: 5923
	[NonSerialized]
	public const int Int_0 = 100;

	// Token: 0x04001724 RID: 5924
	[NonSerialized]
	public int Int_1;

	// Token: 0x04001725 RID: 5925
	[NonSerialized]
	public GClass496.Struct14[] Struct14_0 = new GClass496.Struct14[100];

	// Token: 0x020022BB RID: 8891
	public struct Struct14
	{
		// Token: 0x0400D17F RID: 53631
		public Vector3 WayPos;

		// Token: 0x0400D180 RID: 53632
		public Vector3 Pos;

		// Token: 0x0400D181 RID: 53633
		public Vector3 StartPos;

		// Token: 0x0400D182 RID: 53634
		public EBotLinkResult Type;
	}
}
