using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200094E RID: 2382
[ExecuteInEditMode]
[GAttribute8(20000)]
public class CullingObject : MonoBehaviour, GInterface55, IBotController
{
	// Token: 0x17000B58 RID: 2904
	// (get) Token: 0x06004D53 RID: 19795 RVA: 0x001AB706 File Offset: 0x001A9906
	// (set) Token: 0x06004D54 RID: 19796 RVA: 0x001AB70E File Offset: 0x001A990E
	public int Index { get; set; }

	// Token: 0x17000B59 RID: 2905
	// (get) Token: 0x06004D55 RID: 19797 RVA: 0x001AB717 File Offset: 0x001A9917
	public float CullDistanceSqr
	{
		get
		{
			return this.CullDistance * this.CullDistance;
		}
	}

	// Token: 0x17000B5A RID: 2906
	// (get) Token: 0x06004D56 RID: 19798 RVA: 0x001AB726 File Offset: 0x001A9926
	// (set) Token: 0x06004D57 RID: 19799 RVA: 0x001AB72E File Offset: 0x001A992E
	public bool CullByDistanceOnly
	{
		get
		{
			return this._cullByDistanceOnly;
		}
		set
		{
			this._cullByDistanceOnly = value;
		}
	}

	// Token: 0x17000B5B RID: 2907
	// (get) Token: 0x06004D58 RID: 19800 RVA: 0x001AB737 File Offset: 0x001A9937
	// (set) Token: 0x06004D59 RID: 19801 RVA: 0x001AB73F File Offset: 0x001A993F
	public float Radius
	{
		get
		{
			return this._radius;
		}
		set
		{
			this._radius = value;
		}
	}

	// Token: 0x17000B5C RID: 2908
	// (get) Token: 0x06004D5A RID: 19802 RVA: 0x001AB748 File Offset: 0x001A9948
	// (set) Token: 0x06004D5B RID: 19803 RVA: 0x001AB750 File Offset: 0x001A9950
	public Vector3 Shift
	{
		get
		{
			return this._shift;
		}
		set
		{
			this._shift = value;
		}
	}

	// Token: 0x17000B5D RID: 2909
	// (get) Token: 0x06004D5C RID: 19804 RVA: 0x001AB759 File Offset: 0x001A9959
	public Vector3 Position
	{
		get
		{
			return this.GetTransform().position + this._shift;
		}
	}

	// Token: 0x17000B5E RID: 2910
	// (get) Token: 0x06004D5D RID: 19805 RVA: 0x001AB771 File Offset: 0x001A9971
	public Vector3 SafeMultithreadedPosition
	{
		get
		{
			return this.vector3_0;
		}
	}

	// Token: 0x17000B5F RID: 2911
	// (get) Token: 0x06004D5E RID: 19806 RVA: 0x001AB779 File Offset: 0x001A9979
	public Vector3 ClearTransformPosition
	{
		get
		{
			return this.GetTransform().position;
		}
	}

	// Token: 0x17000B60 RID: 2912
	// (get) Token: 0x06004D5F RID: 19807 RVA: 0x001AB786 File Offset: 0x001A9986
	// (set) Token: 0x06004D60 RID: 19808 RVA: 0x001AB78E File Offset: 0x001A998E
	public bool IsVisible
	{
		get
		{
			return this._isVisible;
		}
		set
		{
			this._isVisible = value;
		}
	}

	// Token: 0x17000B61 RID: 2913
	// (get) Token: 0x06004D61 RID: 19809 RVA: 0x001AB797 File Offset: 0x001A9997
	// (set) Token: 0x06004D62 RID: 19810 RVA: 0x001AB79F File Offset: 0x001A999F
	public float SqrCameraDistance { get; set; }

	// Token: 0x17000B62 RID: 2914
	// (get) Token: 0x06004D63 RID: 19811 RVA: 0x001AB7A8 File Offset: 0x001A99A8
	// (set) Token: 0x06004D64 RID: 19812 RVA: 0x001AB7B0 File Offset: 0x001A99B0
	public bool IsVisibleByCamera { get; set; }

	// Token: 0x06004D65 RID: 19813 RVA: 0x001AB7B9 File Offset: 0x001A99B9
	public virtual void Awake()
	{
	}

	// Token: 0x06004D66 RID: 19814 RVA: 0x001AB7BB File Offset: 0x001A99BB
	public virtual void OnValidate()
	{
		this.OnPreProcess();
	}

	// Token: 0x06004D67 RID: 19815 RVA: 0x001AB7C3 File Offset: 0x001A99C3
	public void OnPreProcess()
	{
		if (this._transform == null)
		{
			this._transform = base.transform;
		}
		DisablerCullingObject.NullClean(this._componentsToTurnOff, this._gameObjectsToTurnOff);
		DisablerCullingObject.SortComponentsToTurnOff(this._componentsToTurnOff, null);
	}

	// Token: 0x06004D68 RID: 19816 RVA: 0x001AB7FC File Offset: 0x001A99FC
	public void Start()
	{
		this.IsAutocullVisible = true;
		if (CullingManager.Instance == null)
		{
			CullingManager.AddEarlyObject(this);
			return;
		}
		this.Register();
	}

	// Token: 0x06004D69 RID: 19817 RVA: 0x003B5CBC File Offset: 0x003B3EBC
	public virtual void CustomUpdate()
	{
		Transform transform = this.GetTransform();
		if (transform.hasChanged)
		{
			this.vector3_0 = this.ClearTransformPosition;
			CullingManager.Instance.UpdateSphere(this);
			transform.hasChanged = false;
		}
	}

	// Token: 0x06004D6A RID: 19818 RVA: 0x001AB81F File Offset: 0x001A9A1F
	public void SetAutocullVisibility(bool flag)
	{
		this.IsAutocullVisible = flag;
		if (flag)
		{
			this.method_0(this.IsVisible);
			return;
		}
		this.method_0(false);
	}

	// Token: 0x17000B63 RID: 2915
	// (get) Token: 0x06004D6B RID: 19819 RVA: 0x001AB83F File Offset: 0x001A9A3F
	// (set) Token: 0x06004D6C RID: 19820 RVA: 0x001AB847 File Offset: 0x001A9A47
	public bool IsAutocullVisible { get; set; }

	// Token: 0x06004D6D RID: 19821 RVA: 0x001AB850 File Offset: 0x001A9A50
	public virtual void SetVisibility(bool isVisible)
	{
		if (this._isVisible == isVisible)
		{
			return;
		}
		this.IsVisible = isVisible;
		this.method_0(isVisible);
	}

	// Token: 0x06004D6E RID: 19822 RVA: 0x001AB86A File Offset: 0x001A9A6A
	public void Register()
	{
		this.Index = CullingManager.Instance.Register(this);
	}

	// Token: 0x06004D6F RID: 19823 RVA: 0x003B5CF8 File Offset: 0x003B3EF8
	public void method_0(bool isVisible)
	{
		GClass997.SetComponentsEnabled(base.gameObject, this, ref this.ienumerator_0, this._componentsToTurnOff, this._gameObjectsToTurnOff, this._componentsSwitchPerFrameOnEnable, this._objectsSwitchPerFrameOnEnable, this._componentsSwitchPerFrameOnDisable, this._objectsSwitchPerFrameOnDisable, isVisible, this.stopwatch_0);
	}

	// Token: 0x06004D70 RID: 19824 RVA: 0x001AB87D File Offset: 0x001A9A7D
	public virtual void OnDestroy()
	{
		this.SetVisibility(true);
		if (CullingManager.Instance != null)
		{
			CullingManager.Instance.Unregister(this);
			return;
		}
		CullingManager.RemoveEarlyObject(this);
	}

	// Token: 0x06004D71 RID: 19825 RVA: 0x001AB8A5 File Offset: 0x001A9AA5
	public void OnDrawGizmosSelected()
	{
		if (!this._drawSphere)
		{
			return;
		}
		Gizmos.color = (this.IsVisible ? Color.yellow : Color.red);
		Gizmos.DrawWireSphere(this.Position, this._radius);
	}

	// Token: 0x06004D72 RID: 19826 RVA: 0x001AB8DA File Offset: 0x001A9ADA
	public virtual Transform GetTransform()
	{
		return this._transform;
	}

	// Token: 0x06004D73 RID: 19827 RVA: 0x001AB8E2 File Offset: 0x001A9AE2
	public void SortComponentsToTurnOff()
	{
	}

	// Token: 0x040044A1 RID: 17569
	[SerializeField]
	protected float CullDistance = 80f;

	// Token: 0x040044A2 RID: 17570
	[SerializeField]
	protected float _radius = 1f;

	// Token: 0x040044A3 RID: 17571
	[SerializeField]
	protected Vector3 _shift;

	// Token: 0x040044A4 RID: 17572
	[SerializeField]
	private bool _drawSphere = true;

	// Token: 0x040044A5 RID: 17573
	[SerializeField]
	private bool _cullByDistanceOnly = true;

	// Token: 0x040044A6 RID: 17574
	[SerializeField]
	protected List<Component> _componentsToTurnOff = new List<Component>();

	// Token: 0x040044A7 RID: 17575
	[HideInInspector]
	[SerializeField]
	private List<DisablerCullingObject.ComponentState> _componentsToTurnOffDefaultState;

	// Token: 0x040044A8 RID: 17576
	[SerializeField]
	private List<GameObject> _gameObjectsToTurnOff;

	// Token: 0x040044A9 RID: 17577
	[SerializeField]
	private Transform _transform;

	// Token: 0x040044AA RID: 17578
	[CompilerGenerated]
	private int int_0;

	// Token: 0x040044AB RID: 17579
	private Vector3 vector3_0;

	// Token: 0x040044AC RID: 17580
	protected bool _isVisible;

	// Token: 0x040044AD RID: 17581
	[CompilerGenerated]
	private float float_0;

	// Token: 0x040044AE RID: 17582
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x040044AF RID: 17583
	[CompilerGenerated]
	private bool bool_1;

	// Token: 0x040044B0 RID: 17584
	[SerializeField]
	private int _componentsSwitchPerFrameOnEnable = 25;

	// Token: 0x040044B1 RID: 17585
	[SerializeField]
	private int _objectsSwitchPerFrameOnEnable = 25;

	// Token: 0x040044B2 RID: 17586
	[SerializeField]
	private int _componentsSwitchPerFrameOnDisable = 25;

	// Token: 0x040044B3 RID: 17587
	[SerializeField]
	private int _objectsSwitchPerFrameOnDisable = 25;

	// Token: 0x040044B4 RID: 17588
	private Stopwatch stopwatch_0 = new Stopwatch();

	// Token: 0x040044B5 RID: 17589
	private IEnumerator ienumerator_0;
}
