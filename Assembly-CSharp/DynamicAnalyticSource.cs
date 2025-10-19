using System;

// Token: 0x020008A8 RID: 2216
public class DynamicAnalyticSource : AnalyticSource
{
	// Token: 0x06004842 RID: 18498 RVA: 0x001A7DD6 File Offset: 0x001A5FD6
	public override void Start()
	{
		AmbientLight.AddDynamicAnalyticSource(this);
		base.UpdateSettings();
	}

	// Token: 0x06004843 RID: 18499 RVA: 0x001A7DE4 File Offset: 0x001A5FE4
	public override void OnEnable()
	{
		AmbientLight.AddDynamicAnalyticSource(this);
		base.UpdateSettings();
	}

	// Token: 0x06004844 RID: 18500 RVA: 0x001A7DF2 File Offset: 0x001A5FF2
	public override void OnDisable()
	{
		AmbientLight.RemoveDynamicAnalyticSource(this);
	}

	// Token: 0x06004845 RID: 18501 RVA: 0x001A7DFA File Offset: 0x001A5FFA
	public void UpdateDynamicValues()
	{
		if (!base.transform.hasChanged)
		{
			return;
		}
		this.Bounds.center = base.transform.position;
		this.LocalToWorldMatrix = base.transform.localToWorldMatrix;
	}
}
