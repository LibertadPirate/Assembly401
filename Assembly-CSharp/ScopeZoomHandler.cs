using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Bsg.GameSettings;
using Comfort.Common;
using EFT.CameraControl;
using EFT.InputSystem;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200079B RID: 1947
public class ScopeZoomHandler : MonoBehaviour
{
	// Token: 0x140000DF RID: 223
	// (add) Token: 0x060040EE RID: 16622 RVA: 0x0036E498 File Offset: 0x0036C698
	// (remove) Token: 0x060040EF RID: 16623 RVA: 0x0036E4D0 File Offset: 0x0036C6D0
	public event Action<ESmoothScopeState> OnSmoothScopeStateChanged
	{
		[CompilerGenerated]
		add
		{
			Action<ESmoothScopeState> action = this.action_0;
			Action<ESmoothScopeState> action2;
			do
			{
				action2 = action;
				Action<ESmoothScopeState> value2 = (Action<ESmoothScopeState>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ESmoothScopeState>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ESmoothScopeState> action = this.action_0;
			Action<ESmoothScopeState> action2;
			do
			{
				action2 = action;
				Action<ESmoothScopeState> value2 = (Action<ESmoothScopeState>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ESmoothScopeState>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000E0 RID: 224
	// (add) Token: 0x060040F0 RID: 16624 RVA: 0x0036E508 File Offset: 0x0036C708
	// (remove) Token: 0x060040F1 RID: 16625 RVA: 0x0036E540 File Offset: 0x0036C740
	public event Action<float> OnSmoothSensetivityChange
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_1;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_1;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000A25 RID: 2597
	// (get) Token: 0x060040F2 RID: 16626 RVA: 0x001A2D6C File Offset: 0x001A0F6C
	// (set) Token: 0x060040F3 RID: 16627 RVA: 0x001A2D74 File Offset: 0x001A0F74
	public ScopePrefabCache ScopeCache { get; set; }

	// Token: 0x17000A26 RID: 2598
	// (get) Token: 0x060040F4 RID: 16628 RVA: 0x001A2D7D File Offset: 0x001A0F7D
	// (set) Token: 0x060040F5 RID: 16629 RVA: 0x001A2D85 File Offset: 0x001A0F85
	public ScopeSmoothCameraData CameraData { get; set; }

	// Token: 0x17000A27 RID: 2599
	// (get) Token: 0x060040F6 RID: 16630 RVA: 0x001A2D8E File Offset: 0x001A0F8E
	public float FiledOfView
	{
		get
		{
			return this.float_1;
		}
	}

	// Token: 0x17000A28 RID: 2600
	// (get) Token: 0x060040F7 RID: 16631 RVA: 0x001A2D96 File Offset: 0x001A0F96
	public float BlendFactor
	{
		get
		{
			return this.method_13();
		}
	}

	// Token: 0x17000A29 RID: 2601
	// (get) Token: 0x060040F8 RID: 16632 RVA: 0x001A2D9E File Offset: 0x001A0F9E
	public float Single_0
	{
		get
		{
			return this.iadjustableOpticData_0.MinMaxFov.x;
		}
	}

	// Token: 0x17000A2A RID: 2602
	// (get) Token: 0x060040F9 RID: 16633 RVA: 0x001A2DB0 File Offset: 0x001A0FB0
	public float Single_1
	{
		get
		{
			return this.iadjustableOpticData_0.MinMaxFov.y;
		}
	}

	// Token: 0x17000A2B RID: 2603
	// (get) Token: 0x060040FA RID: 16634 RVA: 0x001A2DC2 File Offset: 0x001A0FC2
	public float Single_2
	{
		get
		{
			return this.iadjustableOpticData_0.MinMaxFov.z;
		}
	}

	// Token: 0x060040FB RID: 16635 RVA: 0x0036E578 File Offset: 0x0036C778
	public void Awake()
	{
		this.ScopeCache = base.GetComponent<ScopePrefabCache>();
		this.CameraData = base.GetComponent<ScopeSmoothCameraData>();
		this.CameraData.ScopeZoomHandler = this;
		OpticSight[] componentsInChildren = base.GetComponentsInChildren<OpticSight>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].CameraData = this.CameraData;
		}
	}

	// Token: 0x060040FC RID: 16636 RVA: 0x0036E5D0 File Offset: 0x0036C7D0
	public void Init(SightComponent sightComponent)
	{
		if (!sightComponent.AdjustableOpticData.IsAdjustableOptic)
		{
			return;
		}
		this.sightComponent_0 = sightComponent;
		this.iadjustableOpticData_0 = sightComponent.AdjustableOpticData;
		if (this.sightComponent_0.ScopeZoomValue == 0f)
		{
			this.sightComponent_0.ScopeZoomValue = this.Single_0;
		}
		this.float_1 = Mathf.Clamp(this.sightComponent_0.ScopeZoomValue, this.Single_1, this.Single_0);
		this.method_9();
		this.float_6 = Mathf.Abs(this.Single_0 - this.Single_1);
		this.float_4 = this.float_1;
		this.float_2 = this.float_1;
		this.esmoothScopeState_1 = this.esmoothScopeState_0;
		this.method_11();
	}

	// Token: 0x060040FD RID: 16637 RVA: 0x0036E68C File Offset: 0x0036C88C
	public void OnEnable()
	{
		ControlSettingsClass settings = Singleton<SharedGameSettingsClass>.Instance.Control.Settings;
		this.compositeDisposableClass.AddDisposable(settings.UserKeyBindings.Bind(new Action<List<KeyGroup>>(this.method_0)));
	}

	// Token: 0x060040FE RID: 16638 RVA: 0x001A2DD4 File Offset: 0x001A0FD4
	public void OnDisable()
	{
		this.compositeDisposableClass.Dispose();
	}

	// Token: 0x060040FF RID: 16639 RVA: 0x001A2DE1 File Offset: 0x001A0FE1
	public void OnDestroy()
	{
		this.compositeDisposableClass.Dispose();
	}

	// Token: 0x06004100 RID: 16640 RVA: 0x0036E6CC File Offset: 0x0036C8CC
	public void method_0(List<KeyGroup> userKeyBindings)
	{
		foreach (KeyGroup keyGroup in userKeyBindings)
		{
			if (keyGroup.keyName == EGameKey.ScopeZoomIn)
			{
				this.keyGroup_0 = keyGroup;
			}
			if (keyGroup.keyName == EGameKey.ScopeZoomOut)
			{
				this.keyGroup_1 = keyGroup;
			}
		}
	}

	// Token: 0x06004101 RID: 16641 RVA: 0x001A2DEE File Offset: 0x001A0FEE
	public void SetUpdateEnable(bool updateEnable)
	{
		this.bool_1 = updateEnable;
	}

	// Token: 0x06004102 RID: 16642 RVA: 0x001A2DF7 File Offset: 0x001A0FF7
	public void Update()
	{
		if (!this.bool_1)
		{
			return;
		}
		this.method_4();
		this.method_1();
		this.method_10();
	}

	// Token: 0x06004103 RID: 16643 RVA: 0x001A2E14 File Offset: 0x001A1014
	public void UpdateScope()
	{
		this.method_4();
		this.method_1();
		this.method_2();
		this.method_10();
	}

	// Token: 0x06004104 RID: 16644 RVA: 0x0036E738 File Offset: 0x0036C938
	public void method_1()
	{
		OpticRetrice opticRetrice = CameraClass.Instance.OpticCameraManager.OpticRetrice;
		if (!opticRetrice.CanUpdate)
		{
			return;
		}
		float value = Mathf.Clamp((1f - this.BlendFactor) * 100f, 0f, 100f);
		opticRetrice.Renderer.SetBlendShapeWeight(0, value);
		opticRetrice.UpdateTransform(this.ScopeCache.CurrentModOpticSight);
	}

	// Token: 0x06004105 RID: 16645 RVA: 0x0036E7A0 File Offset: 0x0036C9A0
	public void method_2()
	{
		float adjustableOpticSensitivity = this.iadjustableOpticData_0.AdjustableOpticSensitivity;
		float adjustableOpticSensitivityMax = this.iadjustableOpticData_0.AdjustableOpticSensitivityMax;
		float obj = Mathf.Lerp(adjustableOpticSensitivity, adjustableOpticSensitivityMax, this.method_12());
		Action<float> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(obj);
	}

	// Token: 0x06004106 RID: 16646 RVA: 0x0036E7E4 File Offset: 0x0036C9E4
	public float method_3()
	{
		ScopeZoomHandler.Struct113 @struct;
		@struct.settings = Singleton<SharedGameSettingsClass>.Instance.Control.Settings;
		@struct.inverseAxis = @struct.settings.InvertedYAxis;
		@struct.scroll = Input.mouseScrollDelta.y * @struct.settings.OpticSensitivity;
		float result;
		if (ScopeZoomHandler.smethod_0(this.keyGroup_0, true, out result, ref @struct))
		{
			return result;
		}
		float result2;
		if (ScopeZoomHandler.smethod_0(this.keyGroup_1, false, out result2, ref @struct))
		{
			return result2;
		}
		return 0f;
	}

	// Token: 0x06004107 RID: 16647 RVA: 0x0036E868 File Offset: 0x0036CA68
	public void method_4()
	{
		this.float_8 = this.method_3();
		if (!this.float_8.IsZero())
		{
			this.method_5();
			this.float_4 = Mathf.Clamp(this.float_4, this.Single_1, this.Single_0);
			this.float_5 = Mathf.InverseLerp(this.Single_1, this.Single_0, this.float_4);
			float num = this.CameraData.FieldOfViewCurve.Evaluate(this.float_5);
			this.float_2 = this.float_6 * num + this.Single_1;
			this.float_2 = Mathf.Clamp(this.float_2, this.Single_1, this.Single_0);
			this.float_7 = this.float_8;
		}
		this.bool_0 = (Mathf.Abs(this.float_1 - this.float_2) < 0.0001f);
		if (!this.bool_0)
		{
			float maxDelta = this.Single_2 * Mathf.Abs(this.float_3) * Time.deltaTime;
			this.float_1 = Mathf.MoveTowards(this.float_1, this.float_2, maxDelta);
			this.float_1 = Mathf.Clamp(this.float_1, this.Single_1, this.Single_0);
			this.sightComponent_0.ScopeZoomValue = this.float_1;
			this.method_9();
			return;
		}
		this.float_3 = 0f;
	}

	// Token: 0x06004108 RID: 16648 RVA: 0x0036E9C0 File Offset: 0x0036CBC0
	public void method_5()
	{
		if ((this.float_8 <= 0f || this.float_7 >= 0f) && (this.float_8 >= 0f || this.float_7 <= 0f))
		{
			this.method_7();
			return;
		}
		if (!this.bool_0 && this.esmoothScopeState_0 == ESmoothScopeState.SmoothValue)
		{
			this.method_6();
			return;
		}
		this.method_7();
	}

	// Token: 0x06004109 RID: 16649 RVA: 0x001A2E2E File Offset: 0x001A102E
	public void method_6()
	{
		this.float_3 = 0f;
		this.float_4 = this.float_1;
	}

	// Token: 0x0600410A RID: 16650 RVA: 0x001A2E47 File Offset: 0x001A1047
	public void method_7()
	{
		this.float_3 += this.float_8 * this.iadjustableOpticData_0.ZoomSensitivity;
		this.float_4 -= this.float_3;
	}

	// Token: 0x0600410B RID: 16651 RVA: 0x001A2E7B File Offset: 0x001A107B
	public void method_8()
	{
		this.float_3 = 0f;
		this.float_8 = 0f;
		this.float_7 = 0f;
	}

	// Token: 0x0600410C RID: 16652 RVA: 0x0036EA34 File Offset: 0x0036CC34
	public void ForceChangeScopeState()
	{
		if (this.sightComponent_0 != null && this.iadjustableOpticData_0 != null)
		{
			float num = Mathf.Abs(this.float_1 - this.Single_0);
			float num2 = Mathf.Abs(this.float_1 - this.Single_1);
			if (num > num2)
			{
				this.float_1 = this.Single_0;
				this.float_2 = this.Single_0;
				this.esmoothScopeState_1 = ESmoothScopeState.Max;
			}
			else
			{
				this.float_1 = this.Single_1;
				this.float_2 = this.Single_1;
				this.esmoothScopeState_1 = ESmoothScopeState.Min;
			}
			this.float_4 = this.float_1;
			this.sightComponent_0.ScopeZoomValue = this.float_1;
			this.method_11();
			this.method_9();
			return;
		}
	}

	// Token: 0x0600410D RID: 16653 RVA: 0x0036EAEC File Offset: 0x0036CCEC
	public void method_9()
	{
		ESmoothScopeState esmoothScopeState = this.esmoothScopeState_0;
		if (this.float_1.ApproxEquals(this.Single_0))
		{
			this.esmoothScopeState_0 = ESmoothScopeState.Min;
			this.esmoothScopeState_1 = ESmoothScopeState.Min;
			this.method_8();
		}
		else if (this.float_1.ApproxEquals(this.Single_1))
		{
			this.esmoothScopeState_0 = ESmoothScopeState.Max;
			this.esmoothScopeState_1 = ESmoothScopeState.Max;
			this.method_8();
		}
		else
		{
			this.esmoothScopeState_0 = ESmoothScopeState.SmoothValue;
		}
		if (esmoothScopeState == this.esmoothScopeState_0)
		{
			return;
		}
		Action<ESmoothScopeState> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this.esmoothScopeState_0);
	}

	// Token: 0x0600410E RID: 16654 RVA: 0x001A2E9E File Offset: 0x001A109E
	public void method_10()
	{
		if (this.bool_0)
		{
			return;
		}
		this.method_11();
	}

	// Token: 0x0600410F RID: 16655 RVA: 0x0036EB78 File Offset: 0x0036CD78
	public void method_11()
	{
		float t = Mathf.InverseLerp(this.Single_0, this.Single_1, this.float_1);
		this.ScopeSwitcher.rotation = this.method_14(this.StartPivot.rotation, this.EndPivot.rotation, t, !this.InverseRotation);
	}

	// Token: 0x06004110 RID: 16656 RVA: 0x001A2EAF File Offset: 0x001A10AF
	public float method_12()
	{
		return Mathf.InverseLerp(this.Single_0, this.Single_1, this.float_1);
	}

	// Token: 0x06004111 RID: 16657 RVA: 0x0036EBD0 File Offset: 0x0036CDD0
	public float method_13()
	{
		float time = this.method_12();
		return this.CameraData.ReticleBlendCurve.Evaluate(time);
	}

	// Token: 0x06004112 RID: 16658 RVA: 0x0036EBF8 File Offset: 0x0036CDF8
	public Quaternion method_14(Quaternion p, Quaternion q, float t, bool shortWay)
	{
		float num = Quaternion.Dot(p, q);
		if (shortWay && num < 0f)
		{
			return this.method_14(this.method_15(p, -1f), q, t, true);
		}
		float num2 = Mathf.Acos(num);
		Quaternion p2 = this.method_15(p, Mathf.Sin((1f - t) * num2));
		Quaternion q2 = this.method_15(q, Mathf.Sin(t * num2));
		float scalar = 1f / Mathf.Sin(num2);
		return this.method_15(this.method_16(p2, q2), scalar);
	}

	// Token: 0x06004113 RID: 16659 RVA: 0x001A2EC8 File Offset: 0x001A10C8
	public Quaternion method_15(Quaternion input, float scalar)
	{
		return new Quaternion(input.x * scalar, input.y * scalar, input.z * scalar, input.w * scalar);
	}

	// Token: 0x06004114 RID: 16660 RVA: 0x001A2EEF File Offset: 0x001A10EF
	public Quaternion method_16(Quaternion p, Quaternion q)
	{
		return new Quaternion(p.x + q.x, p.y + q.y, p.z + q.z, p.w + q.w);
	}

	// Token: 0x06004116 RID: 16662 RVA: 0x0036EC7C File Offset: 0x0036CE7C
	[CompilerGenerated]
	public static bool smethod_0(KeyGroup keyGroup, bool positive, out float value, ref ScopeZoomHandler.Struct113 struct113_0)
	{
		value = 0f;
		foreach (InputSource inputSource in keyGroup.variants)
		{
			if (inputSource.isAxis)
			{
				positive = (struct113_0.inverseAxis ? inputSource.positiveAxis : (!inputSource.positiveAxis));
				if (struct113_0.scroll.IsZero() || struct113_0.scroll.Positive() != positive)
				{
					continue;
				}
				if (ScopeZoomHandler.smethod_1(inputSource))
				{
					value = (struct113_0.inverseAxis ? (-struct113_0.scroll) : struct113_0.scroll);
					return true;
				}
			}
			if (inputSource.keyCode.Count > 0 && ScopeZoomHandler.smethod_1(inputSource))
			{
				value = (positive ? (-struct113_0.settings.OpticSensitivity) : struct113_0.settings.OpticSensitivity);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004117 RID: 16663 RVA: 0x0036ED84 File Offset: 0x0036CF84
	[CompilerGenerated]
	public static bool smethod_1(InputSource variant)
	{
		using (List<KeyCode>.Enumerator enumerator = variant.keyCode.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!Input.GetKey(enumerator.Current))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x040034AE RID: 13486
	[CompilerGenerated]
	private Action<ESmoothScopeState> action_0;

	// Token: 0x040034AF RID: 13487
	[CompilerGenerated]
	private Action<float> action_1;

	// Token: 0x040034B0 RID: 13488
	private const float float_0 = 0.0001f;

	// Token: 0x040034B1 RID: 13489
	public Transform ScopeSwitcher;

	// Token: 0x040034B2 RID: 13490
	public Transform StartPivot;

	// Token: 0x040034B3 RID: 13491
	public Transform EndPivot;

	// Token: 0x040034B4 RID: 13492
	[Space]
	public bool InverseRotation;

	// Token: 0x040034B5 RID: 13493
	[CompilerGenerated]
	private ScopePrefabCache scopePrefabCache_0;

	// Token: 0x040034B6 RID: 13494
	[CompilerGenerated]
	private ScopeSmoothCameraData scopeSmoothCameraData_0;

	// Token: 0x040034B7 RID: 13495
	private float float_1;

	// Token: 0x040034B8 RID: 13496
	private float float_2;

	// Token: 0x040034B9 RID: 13497
	private float float_3;

	// Token: 0x040034BA RID: 13498
	private float float_4;

	// Token: 0x040034BB RID: 13499
	private float float_5 = 1f;

	// Token: 0x040034BC RID: 13500
	private float float_6;

	// Token: 0x040034BD RID: 13501
	private float float_7;

	// Token: 0x040034BE RID: 13502
	private bool bool_0;

	// Token: 0x040034BF RID: 13503
	private bool bool_1;

	// Token: 0x040034C0 RID: 13504
	private ESmoothScopeState esmoothScopeState_0;

	// Token: 0x040034C1 RID: 13505
	private ESmoothScopeState esmoothScopeState_1;

	// Token: 0x040034C2 RID: 13506
	private IAdjustableOpticData iadjustableOpticData_0;

	// Token: 0x040034C3 RID: 13507
	private float float_8;

	// Token: 0x040034C4 RID: 13508
	private SightComponent sightComponent_0;

	// Token: 0x040034C5 RID: 13509
	private CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x040034C6 RID: 13510
	private KeyGroup keyGroup_0;

	// Token: 0x040034C7 RID: 13511
	private KeyGroup keyGroup_1;

	// Token: 0x020024D0 RID: 9424
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct113
	{
		// Token: 0x0400D9B5 RID: 55733
		public GameSetting<bool> inverseAxis;

		// Token: 0x0400D9B6 RID: 55734
		public float scroll;

		// Token: 0x0400D9B7 RID: 55735
		public ControlSettingsClass settings;
	}
}
