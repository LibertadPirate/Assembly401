using System;
using EFT.Vehicle;
using UnityEngine;

// Token: 0x0200086D RID: 2157
public class BTRExhaustSmokeController : MonoBehaviour
{
	// Token: 0x060045C0 RID: 17856 RVA: 0x001A6119 File Offset: 0x001A4319
	public void Start()
	{
		this.btrview_0 = BTRControllerClass.Instance.BtrView;
		this.method_4();
		this.btrview_0.OnStateChanged += this.method_2;
	}

	// Token: 0x060045C1 RID: 17857 RVA: 0x001A6148 File Offset: 0x001A4348
	public void OnDestroy()
	{
		if (this.btrview_0 != null)
		{
			this.btrview_0.OnStateChanged -= this.method_2;
		}
	}

	// Token: 0x060045C2 RID: 17858 RVA: 0x001A616F File Offset: 0x001A436F
	public void Update()
	{
		if (this.btrview_0 == null)
		{
			return;
		}
		this.method_0();
		this.method_1();
	}

	// Token: 0x060045C3 RID: 17859 RVA: 0x00386058 File Offset: 0x00384258
	public void method_0()
	{
		if (!this.bool_1 && this.btrview_0.RouteState == EVehicleRouteState.OnRoute)
		{
			this.method_3();
			this.bool_1 = true;
			return;
		}
		if (this.bool_1 && this.btrview_0.RouteState == EVehicleRouteState.OnDepot)
		{
			this.method_4();
			this.bool_1 = false;
		}
	}

	// Token: 0x060045C4 RID: 17860 RVA: 0x003860AC File Offset: 0x003842AC
	public void method_1()
	{
		if (!this.bool_0 && this.btrview_0.CurrentSpeed > 0f)
		{
			this.float_1 += Time.deltaTime;
			if (this.float_1 >= this._lightModeTimeChange)
			{
				this.method_4();
				this.method_6();
				this.bool_0 = true;
				this.float_1 = 0f;
				return;
			}
			this.method_5();
		}
	}

	// Token: 0x060045C5 RID: 17861 RVA: 0x001A618C File Offset: 0x001A438C
	public void method_2(EBtrState state)
	{
		switch (state)
		{
		case EBtrState.Stop:
			this.method_4();
			return;
		case EBtrState.StopPaid:
			this.method_4();
			return;
		case EBtrState.Running:
			this.method_3();
			this.bool_0 = false;
			return;
		default:
			return;
		}
	}

	// Token: 0x060045C6 RID: 17862 RVA: 0x00386118 File Offset: 0x00384318
	public void method_3()
	{
		BTRExhaustSmokeVisual[] exhaustEffects = this._exhaustEffects;
		for (int i = 0; i < exhaustEffects.Length; i++)
		{
			exhaustEffects[i].SetProperties(this._movingProperties.LifetimeMinMax, this._movingProperties.SizeMinMax, this._movingProperties.Rate, this._movingProperties.Speed, this._movingProperties.Color);
		}
	}

	// Token: 0x060045C7 RID: 17863 RVA: 0x0038617C File Offset: 0x0038437C
	public void method_4()
	{
		BTRExhaustSmokeVisual[] exhaustEffects = this._exhaustEffects;
		for (int i = 0; i < exhaustEffects.Length; i++)
		{
			exhaustEffects[i].SetProperties(this._idleProperties.LifetimeMinMax, this._idleProperties.SizeMinMax, this._idleProperties.Rate, this._idleProperties.Speed, this._idleProperties.Color);
		}
	}

	// Token: 0x060045C8 RID: 17864 RVA: 0x003861E0 File Offset: 0x003843E0
	public void method_5()
	{
		BTRExhaustSmokeVisual[] exhaustEffects = this._exhaustEffects;
		for (int i = 0; i < exhaustEffects.Length; i++)
		{
			exhaustEffects[i].SetProperties(this.vector2_0, 100f);
		}
	}

	// Token: 0x060045C9 RID: 17865 RVA: 0x00386218 File Offset: 0x00384418
	public void method_6()
	{
		BTRExhaustSmokeVisual[] exhaustEffects = this._exhaustEffects;
		for (int i = 0; i < exhaustEffects.Length; i++)
		{
			exhaustEffects[i].SetProperties(this.vector2_1, 100f);
		}
	}

	// Token: 0x04003A35 RID: 14901
	private const float float_0 = 100f;

	// Token: 0x04003A36 RID: 14902
	private readonly Vector2 vector2_0 = new Vector2(0.4f, 0.7f);

	// Token: 0x04003A37 RID: 14903
	private readonly Vector2 vector2_1 = new Vector2(0.3f, 0.4f);

	// Token: 0x04003A38 RID: 14904
	[SerializeField]
	private BTRExhaustSmokeVisual[] _exhaustEffects;

	// Token: 0x04003A39 RID: 14905
	[SerializeField]
	private BTRExhaustSmokeProperties _movingProperties;

	// Token: 0x04003A3A RID: 14906
	[SerializeField]
	private BTRExhaustSmokeProperties _idleProperties;

	// Token: 0x04003A3B RID: 14907
	[SerializeField]
	private float _lightModeTimeChange = 5f;

	// Token: 0x04003A3C RID: 14908
	private BTRView btrview_0;

	// Token: 0x04003A3D RID: 14909
	private bool bool_0;

	// Token: 0x04003A3E RID: 14910
	private bool bool_1;

	// Token: 0x04003A3F RID: 14911
	private float float_1;
}
