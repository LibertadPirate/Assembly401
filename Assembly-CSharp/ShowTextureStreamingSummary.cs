using System;
using UnityEngine;

// Token: 0x020007AB RID: 1963
public class ShowTextureStreamingSummary : MonoBehaviour
{
	// Token: 0x0600417E RID: 16766 RVA: 0x001A33C0 File Offset: 0x001A15C0
	public void Start()
	{
		this.ulong_0 = 0UL;
	}

	// Token: 0x0600417F RID: 16767 RVA: 0x001A33D1 File Offset: 0x001A15D1
	public string HumanReadableSize(ulong size)
	{
		return string.Format("{0:0.0}M", size / 1048576f);
	}

	// Token: 0x06004180 RID: 16768 RVA: 0x003701AC File Offset: 0x0036E3AC
	public void method_0(string text)
	{
		float num = (float)GUI.skin.font.lineHeight;
		GUI.Label(this.rect_0, text);
		this.rect_0.y = this.rect_0.y + num;
	}

	// Token: 0x06004181 RID: 16769 RVA: 0x003701EC File Offset: 0x0036E3EC
	public void OnGUI()
	{
		this.rect_0 = new Rect(this.X, this.Y, (float)Screen.width - this.X, (float)Screen.height - this.Y);
		if (!SystemInfo.supportsMipStreaming)
		{
			this.method_0("Texture streaming unsupported");
		}
		if (!QualitySettings.streamingMipmapsActive)
		{
			this.method_0("Texture streaming disabled");
			return;
		}
		if (QualitySettings.streamingMipmapsMemoryBudget == 0f)
		{
			this.method_0("No texture streaming budget");
			return;
		}
		if (Texture.totalTextureMemory == 0UL)
		{
			this.method_0("No texture memory needed");
			return;
		}
		if (Texture.desiredTextureMemory > this.ulong_0)
		{
			this.ulong_0 = Texture.desiredTextureMemory;
		}
		ulong num = (ulong)(1048576f * QualitySettings.streamingMipmapsMemoryBudget);
		float num2 = 100UL * Texture.desiredTextureMemory / num;
		this.method_0(string.Format("Memory budget utilisation {0:0.0}% of {1} texture budget", num2, this.HumanReadableSize(num)));
		if (this.ulong_0 > num)
		{
			ulong size = this.ulong_0 - num;
			this.method_0(string.Format("Memory exceeds budget by {0}", this.HumanReadableSize(size)));
		}
		else
		{
			ulong size2 = Texture.totalTextureMemory - this.ulong_0;
			float num3 = 100UL * this.ulong_0 / Texture.totalTextureMemory;
			this.method_0(string.Format("Memory saving at least {0} with streaming enabled ( at {1:0.0}% of original {2}) - ignoring caching", this.HumanReadableSize(size2), num3, this.HumanReadableSize(Texture.totalTextureMemory)));
		}
		if (num2 < (float)this.MemoryBudgetPercentThreshold)
		{
			this.method_0(string.Format("Reduce the Memory Budget closer to {0}", this.HumanReadableSize(Texture.desiredTextureMemory)));
		}
		else if (Texture.desiredTextureMemory > num)
		{
			this.method_0(string.Format("Raise Memory Budget above {0}", this.HumanReadableSize(Texture.desiredTextureMemory)));
		}
		float num4 = 100UL * (Texture.totalTextureMemory - Texture.nonStreamingTextureMemory) / Texture.totalTextureMemory;
		if (num4 < (float)this.TextureStreamingPercentThreshold)
		{
			this.method_0(string.Format("Mark more textures streaming to improve savings ({0:0.0}% texture memory marked as streaming)", num4));
		}
		if (!Texture.streamingTextureDiscardUnusedMips)
		{
			this.method_0("Consider turning on Texture.streamingTextureDiscardUnusedMips to analyse without cached textures");
		}
	}

	// Token: 0x04003507 RID: 13575
	public float X = 10f;

	// Token: 0x04003508 RID: 13576
	public float Y = 20f;

	// Token: 0x04003509 RID: 13577
	public int MemoryBudgetPercentThreshold = 80;

	// Token: 0x0400350A RID: 13578
	public int TextureStreamingPercentThreshold = 50;

	// Token: 0x0400350B RID: 13579
	private ulong ulong_0;

	// Token: 0x0400350C RID: 13580
	private Rect rect_0;
}
