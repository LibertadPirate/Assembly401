using System;
using System.Numerics;
using EFT.UI;

// Token: 0x02001D62 RID: 7522
public class GClass3742
{
	// Token: 0x0600E669 RID: 58985 RVA: 0x002115E9 File Offset: 0x0020F7E9
	public GClass3742(string name, Vector2 labelPosition, Vector2 playerPosition, EMapType mapType, float scale = 1f)
	{
		this.Scale = scale;
		this.Name = name;
		this.LabelPosition = labelPosition;
		this.PlayerPosition = playerPosition;
		this.MapType = mapType;
	}

	// Token: 0x0400AE63 RID: 44643
	public readonly string Name;

	// Token: 0x0400AE64 RID: 44644
	public readonly Vector2 LabelPosition;

	// Token: 0x0400AE65 RID: 44645
	public readonly Vector2 PlayerPosition;

	// Token: 0x0400AE66 RID: 44646
	public readonly EMapType MapType;

	// Token: 0x0400AE67 RID: 44647
	public readonly float Scale;
}
