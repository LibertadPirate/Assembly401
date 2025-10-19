using System;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000756 RID: 1878
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(LimbIK))]
public class KibaIK : MonoBehaviour
{
	// Token: 0x06003E5E RID: 15966 RVA: 0x001A1165 File Offset: 0x0019F365
	public void Start()
	{
		this.animator_0 = base.GetComponent<Animator>();
		this.limbIK_0 = base.GetComponent<LimbIK>();
		this.animator_0.SetFloat("UnderMod", 2f);
	}

	// Token: 0x06003E5F RID: 15967 RVA: 0x003662AC File Offset: 0x003644AC
	public void Update()
	{
		this.animator_0.SetFloat("UnderMod", (float)this.GripType);
		if (this.GripType == 0)
		{
			IKSolverTrigonometric solver = this.limbIK_0.solver;
			IKSolver solver2 = this.limbIK_0.solver;
			float ikpositionWeight = 0f;
			float ikrotationWeight = 0f;
			solver2.IKPositionWeight = ikpositionWeight;
			solver.IKRotationWeight = ikrotationWeight;
			return;
		}
		Time.timeScale = this.TimeScale;
		if (this.animationCurve_0 == null)
		{
			return;
		}
		this.float_0 = Mathf.Clamp01(this.animationCurve_0.Evaluate(this.float_2));
		this.animator_0.SetFloat("GripWeight", this.float_0);
		this.limbIK_0.solver.IKRotationWeight = (this.limbIK_0.solver.IKPositionWeight = this.float_0);
		this.float_2 += Time.deltaTime * this.float_1;
		if ((this.float_0 == 1f && this.animationCurve_0 == this.OnCurve) || (this.float_0 == 0f && this.animationCurve_0 == this.OffCurve))
		{
			this.animationCurve_0 = null;
		}
	}

	// Token: 0x06003E60 RID: 15968 RVA: 0x003663CC File Offset: 0x003645CC
	public void GripOn(float t)
	{
		if (this.animationCurve_0 != this.OnCurve)
		{
			Debug.Log("Init Grip On");
			this.animationCurve_0 = this.OnCurve;
			this.float_2 = 0f;
		}
		else
		{
			Debug.LogError("ALREADY ON STATE");
		}
		this.float_1 = 1f / Mathf.Max(0.0001f, t);
		Debug.Log(this.float_1);
	}

	// Token: 0x06003E61 RID: 15969 RVA: 0x0036643C File Offset: 0x0036463C
	public void GripOff(float t)
	{
		if (this.animationCurve_0 != this.OffCurve)
		{
			Debug.Log("Init Grip Off");
			this.animationCurve_0 = this.OffCurve;
			this.float_2 = 0f;
		}
		else
		{
			Debug.LogError("ALREADY OFF STATE");
		}
		this.float_1 = 1f / Mathf.Max(0.0001f, t);
		Debug.Log(this.float_1);
	}

	// Token: 0x040032AF RID: 12975
	private float float_0;

	// Token: 0x040032B0 RID: 12976
	private Animator animator_0;

	// Token: 0x040032B1 RID: 12977
	private LimbIK limbIK_0;

	// Token: 0x040032B2 RID: 12978
	private AnimationCurve animationCurve_0;

	// Token: 0x040032B3 RID: 12979
	[Header("Curves")]
	public AnimationCurve OnCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 1f, 1f),
		new Keyframe(1f, 1f, 1f, 1f)
	});

	// Token: 0x040032B4 RID: 12980
	public AnimationCurve OffCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f, -1f, -1f),
		new Keyframe(1f, 0f, -1f, -1f)
	});

	// Token: 0x040032B5 RID: 12981
	private float float_1 = 1f;

	// Token: 0x040032B6 RID: 12982
	[Header("Debug")]
	public float TimeScale = 1f;

	// Token: 0x040032B7 RID: 12983
	public int GripType = 1;

	// Token: 0x040032B8 RID: 12984
	private float float_2;
}
