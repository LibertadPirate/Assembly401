using System;
using UnityEngine;

// Token: 0x02000062 RID: 98
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Amplify Motion")]
public class AmplifyMotionEffect : AmplifyMotionEffectBase
{
	// Token: 0x17000114 RID: 276
	// (get) Token: 0x060002D2 RID: 722 RVA: 0x001770D5 File Offset: 0x001752D5
	public new static AmplifyMotionEffect FirstInstance
	{
		get
		{
			return (AmplifyMotionEffect)AmplifyMotionEffectBase.FirstInstance;
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x060002D3 RID: 723 RVA: 0x001770E1 File Offset: 0x001752E1
	public new static AmplifyMotionEffect Instance
	{
		get
		{
			return (AmplifyMotionEffect)AmplifyMotionEffectBase.Instance;
		}
	}
}
