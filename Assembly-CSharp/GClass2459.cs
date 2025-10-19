using System;
using EFT.Hideout;
using UnityEngine;

// Token: 0x0200147C RID: 5244
public class GClass2459 : GInterface260, IDisposable
{
	// Token: 0x1700193B RID: 6459
	// (get) Token: 0x0600A7FF RID: 43007 RVA: 0x001E7B57 File Offset: 0x001E5D57
	public string String_0
	{
		get
		{
			return this.RailCameraMoveSettings_0.Animation.clip.name;
		}
	}

	// Token: 0x0600A800 RID: 43008 RVA: 0x004F81C4 File Offset: 0x004F63C4
	public GClass2459(RailCameraMoveSettings moveSettings)
	{
		this.RailCameraMoveSettings_0 = moveSettings;
		this.RailCameraMoveSettings_0.Animation.enabled = true;
		this.Float_1 = Mathf.Abs(this.RailCameraMoveSettings_0.AnimationSpeed);
		this.RailCameraMoveSettings_0.Animation[this.String_0].speed = 0f;
		this.RailCameraMoveSettings_0.Animation.Play(this.String_0);
	}

	// Token: 0x0600A801 RID: 43009 RVA: 0x001E7B6E File Offset: 0x001E5D6E
	public void Move(Vector3 direction)
	{
		this.method_0(direction);
	}

	// Token: 0x0600A802 RID: 43010 RVA: 0x004F823C File Offset: 0x004F643C
	public void method_0(Vector3 direction)
	{
		float num = this.RailCameraMoveSettings_0.AnimationSpeed * Time.deltaTime;
		if (direction.x < 0f)
		{
			this.Float_0 += (HideoutCamera.NegativeDirection ? num : (-num));
		}
		else if (direction.x > 0f)
		{
			this.Float_0 += (HideoutCamera.NegativeDirection ? (-num) : num);
		}
		this.method_1(this.Float_0);
	}

	// Token: 0x0600A803 RID: 43011 RVA: 0x004F82B8 File Offset: 0x004F64B8
	public void MoveAccordingMousePosition()
	{
		float x = Input.mousePosition.x;
		int width = Screen.width;
		float num = (float)width - this.RailCameraMoveSettings_0.Delta;
		if (x >= 0f && x <= (float)width)
		{
			if (x >= num)
			{
				float num2 = (x - num) * (this.RailCameraMoveSettings_0.AnimationSpeed / this.RailCameraMoveSettings_0.Delta);
				if (HideoutCamera.NegativeDirection)
				{
					num2 *= -1f;
				}
				this.Float_0 += Mathf.Clamp(num2 * Time.deltaTime, -this.Float_1, this.Float_1);
			}
			else if (x <= this.RailCameraMoveSettings_0.Delta)
			{
				float num3 = (this.RailCameraMoveSettings_0.Delta - x) * (this.RailCameraMoveSettings_0.AnimationSpeed / this.RailCameraMoveSettings_0.Delta);
				if (HideoutCamera.NegativeDirection)
				{
					num3 *= -1f;
				}
				this.Float_0 -= Mathf.Clamp(num3 * Time.deltaTime, -this.Float_1, this.Float_1);
			}
			this.method_1(this.Float_0);
			return;
		}
	}

	// Token: 0x0600A804 RID: 43012 RVA: 0x001E7B77 File Offset: 0x001E5D77
	public void SetPosition(object position)
	{
		this.method_1((float)position);
	}

	// Token: 0x0600A805 RID: 43013 RVA: 0x001E7B85 File Offset: 0x001E5D85
	public void method_1(float normalizedTime)
	{
		this.Float_0 = Mathf.Clamp01(normalizedTime);
		this.RailCameraMoveSettings_0.Animation[this.String_0].normalizedTime = this.Float_0;
	}

	// Token: 0x0600A806 RID: 43014 RVA: 0x001E7BB4 File Offset: 0x001E5DB4
	public void Rotate()
	{
	}

	// Token: 0x0600A807 RID: 43015 RVA: 0x001E7BB6 File Offset: 0x001E5DB6
	public void Dispose()
	{
		if (this.RailCameraMoveSettings_0 != null)
		{
			this.RailCameraMoveSettings_0.Animation.enabled = false;
		}
	}

	// Token: 0x040087D5 RID: 34773
	[NonSerialized]
	public RailCameraMoveSettings RailCameraMoveSettings_0;

	// Token: 0x040087D6 RID: 34774
	[NonSerialized]
	public float Float_0;

	// Token: 0x040087D7 RID: 34775
	[NonSerialized]
	public float Float_1;
}
