using System;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000AC5 RID: 2757
public class Class804
{
	// Token: 0x060058F0 RID: 22768 RVA: 0x001B385C File Offset: 0x001B1A5C
	public Class804(float smoothingFactor, float threshold = 0.001f)
	{
		this.Float_0 = smoothingFactor;
		this.Float_1 = threshold;
		this.Float_2 = 0f;
	}

	// Token: 0x17000CDF RID: 3295
	// (get) Token: 0x060058F1 RID: 22769 RVA: 0x001B387D File Offset: 0x001B1A7D
	public float SmoothedEffect
	{
		get
		{
			return this.Float_2;
		}
	}

	// Token: 0x17000CE0 RID: 3296
	// (get) Token: 0x060058F2 RID: 22770 RVA: 0x001B3885 File Offset: 0x001B1A85
	public bool Boolean_0
	{
		get
		{
			return this.Float_2 > this.Float_1;
		}
	}

	// Token: 0x060058F3 RID: 22771 RVA: 0x003E8B54 File Offset: 0x003E6D54
	public void Update(bool isInStairs, float rawHeight, float deltaTime)
	{
		float b = isInStairs ? rawHeight : 0f;
		float t = Mathf.Clamp01(this.Float_0 * deltaTime);
		this.Float_2 = Mathf.Lerp(this.Float_2, b, t);
	}

	// Token: 0x060058F4 RID: 22772 RVA: 0x003E8B90 File Offset: 0x003E6D90
	public bool TryUpdate(SpatialAudioSystem audioSystem, SourceContainerClass container, Transform listenerTransform)
	{
		if (!container.IsValid)
		{
			return false;
		}
		Vector3 currentPosition = container.CurrentPosition;
		bool flag = audioSystem.IsListenerAndSourceInSameRoom(container.CurrentAudioRoom, EAudioRoomTypeMask.IndoorStairs);
		float rawHeight = 0f;
		if (flag && container.Count > 0)
		{
			Vector3 position = listenerTransform.position;
			AudioGroupOcclusionSettings spatialSettings = container[0].SpatialSettings;
			float num = (audioSystem.OcclusionSettings.commonSettings.floorHeight > 0f) ? audioSystem.OcclusionSettings.commonSettings.floorHeight : 3f;
			float time = Mathf.Abs(currentPosition.y - position.y) / num;
			float num2 = spatialSettings.stairsHeightCurve.Evaluate(time);
			rawHeight = Mathf.Clamp01(1f - num2);
		}
		this.Update(flag, rawHeight, Time.deltaTime);
		return this.Boolean_0;
	}

	// Token: 0x04004D9F RID: 19871
	[NonSerialized]
	public float Float_0;

	// Token: 0x04004DA0 RID: 19872
	[NonSerialized]
	public float Float_1;

	// Token: 0x04004DA1 RID: 19873
	[NonSerialized]
	public float Float_2;
}
