using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using EFT.Interactive;
using UnityEngine;

// Token: 0x02000952 RID: 2386
[ExecuteInEditMode]
public class DisablerCullingObject : DisablerCullingObjectBase
{
	// Token: 0x17000B64 RID: 2916
	// (get) Token: 0x06004D83 RID: 19843 RVA: 0x001AB9AB File Offset: 0x001A9BAB
	// (set) Token: 0x06004D84 RID: 19844 RVA: 0x001AB9B3 File Offset: 0x001A9BB3
	public int ComponentsSwitchPerFrameOnEnable
	{
		get
		{
			return this._componentsSwitchPerFrameOnEnable;
		}
		set
		{
			this._componentsSwitchPerFrameOnEnable = value;
		}
	}

	// Token: 0x17000B65 RID: 2917
	// (get) Token: 0x06004D85 RID: 19845 RVA: 0x001AB9BC File Offset: 0x001A9BBC
	// (set) Token: 0x06004D86 RID: 19846 RVA: 0x001AB9C4 File Offset: 0x001A9BC4
	public int ComponentsSwitchPerFrameOnDisable
	{
		get
		{
			return this._componentsSwitchPerFrameOnDisable;
		}
		set
		{
			this._componentsSwitchPerFrameOnDisable = value;
		}
	}

	// Token: 0x17000B66 RID: 2918
	// (get) Token: 0x06004D87 RID: 19847 RVA: 0x001AB9CD File Offset: 0x001A9BCD
	public List<Component> ComponentsToTurnOff
	{
		get
		{
			return this._componentsToTurnOff;
		}
	}

	// Token: 0x06004D88 RID: 19848 RVA: 0x003B5E90 File Offset: 0x003B4090
	public static void NullClean(List<Component> componentsToTurnOff, List<GameObject> gameObjectsToTurnOff)
	{
		if (componentsToTurnOff != null)
		{
			for (int i = componentsToTurnOff.Count - 1; i >= 0; i--)
			{
				Component component = componentsToTurnOff[i];
				if (component == null || component.hideFlags != HideFlags.None)
				{
					componentsToTurnOff.RemoveAt(i);
				}
			}
		}
		if (gameObjectsToTurnOff != null)
		{
			for (int j = gameObjectsToTurnOff.Count - 1; j >= 0; j--)
			{
				GameObject gameObject = gameObjectsToTurnOff[j];
				if (gameObject == null || gameObject.hideFlags != HideFlags.None)
				{
					gameObjectsToTurnOff.RemoveAt(j);
				}
			}
		}
	}

	// Token: 0x06004D89 RID: 19849 RVA: 0x001AB9D5 File Offset: 0x001A9BD5
	public virtual void NullClean()
	{
		DisablerCullingObject.NullClean(this._componentsToTurnOff, this._gameObjectsToTurnOff);
	}

	// Token: 0x06004D8A RID: 19850 RVA: 0x003B5F0C File Offset: 0x003B410C
	public override void PrepareCullingObject()
	{
		base.PrepareCullingObject();
		if (DisablerCullingObject.dictionary_0 == null)
		{
			DisablerCullingObject.dictionary_0 = new Dictionary<Renderer, Bounds>();
		}
		for (int i = 0; i < this._componentsToTurnOff.Count; i++)
		{
			Renderer renderer = this._componentsToTurnOff[i] as Renderer;
			if (renderer != null && renderer != null && !DisablerCullingObject.dictionary_0.ContainsKey(renderer))
			{
				DisablerCullingObject.dictionary_0.Add(renderer, renderer.bounds);
			}
		}
		this.NullClean();
		this.SortComponentsToTurnOff();
		this.method_3();
	}

	// Token: 0x06004D8B RID: 19851 RVA: 0x001AB9E8 File Offset: 0x001A9BE8
	public override void OnDestroy()
	{
		base.OnDestroy();
	}

	// Token: 0x06004D8C RID: 19852 RVA: 0x003B5F94 File Offset: 0x003B4194
	public void method_3()
	{
		bool flag = true;
		for (int i = 0; i < this._componentsToTurnOff.Count; i++)
		{
			Renderer renderer = this._componentsToTurnOff[i] as Renderer;
			if (renderer != null)
			{
				Bounds bounds2;
				Bounds bounds = (DisablerCullingObject.dictionary_0 == null || !DisablerCullingObject.dictionary_0.TryGetValue(renderer, out bounds2)) ? renderer.bounds : bounds2;
				if (flag)
				{
					this._componentsBounds = bounds;
					flag = false;
				}
				else
				{
					this._componentsBounds.Encapsulate(bounds);
				}
			}
		}
		if (flag)
		{
			this._componentsBounds = default(Bounds);
		}
	}

	// Token: 0x06004D8D RID: 19853 RVA: 0x003B6018 File Offset: 0x003B4218
	public override void SetComponentsEnabled(bool isVisible)
	{
		if (this.bool_0)
		{
			return;
		}
		GClass997.SetComponentsEnabled(base.gameObject, this, ref this.ienumerator_0, this._componentsToTurnOff, this._gameObjectsToTurnOff, this._componentsSwitchPerFrameOnEnable, this._objectsSwitchPerFrameOnEnable, this._componentsSwitchPerFrameOnDisable, this._objectsSwitchPerFrameOnDisable, isVisible, this.stopwatch_0);
		GClass997.SetComponentsEnabled(base.gameObject, this, ref this.ienumerator_1, this._compsToTurnOffWhoIgnoreInversedColliders, null, this._componentsSwitchPerFrameOnEnable, this._objectsSwitchPerFrameOnEnable, this._componentsSwitchPerFrameOnDisable, this._objectsSwitchPerFrameOnDisable, this._enteredColliders.Count > 0, this.stopwatch_0);
	}

	// Token: 0x06004D8E RID: 19854 RVA: 0x003B60B0 File Offset: 0x003B42B0
	public void ForceEnable(bool value)
	{
		bool flag = this.bool_0;
		this.bool_0 = false;
		this.SetComponentsEnabled(value);
		this.bool_0 = flag;
	}

	// Token: 0x06004D8F RID: 19855 RVA: 0x001AB9F0 File Offset: 0x001A9BF0
	public void ForceUpdate()
	{
		this.UpdateComponentsStatusOnUpdate();
	}

	// Token: 0x06004D90 RID: 19856 RVA: 0x001AB9F8 File Offset: 0x001A9BF8
	public void LockState(bool value)
	{
		this.bool_0 = value;
		this._updateComponentsStatus = true;
	}

	// Token: 0x06004D91 RID: 19857 RVA: 0x001ABA08 File Offset: 0x001A9C08
	public override void ManualUpdate(float dt)
	{
		base.ManualUpdate(dt);
		if (DisablerCullingObject.dictionary_0 != null)
		{
			DisablerCullingObject.dictionary_0 = null;
		}
	}

	// Token: 0x06004D92 RID: 19858 RVA: 0x003B60DC File Offset: 0x003B42DC
	public void RegisterComponents<T>(IEnumerable<T> components, bool ignoreInverseColliders = false) where T : Component
	{
		bool flag = false;
		foreach (T t in components)
		{
			if (ignoreInverseColliders)
			{
				this._compsToTurnOffWhoIgnoreInversedColliders.Add(t);
			}
			else
			{
				this._componentsToTurnOff.Add(t);
			}
			flag = true;
		}
		if (flag)
		{
			this._updateComponentsStatus = true;
		}
	}

	// Token: 0x06004D93 RID: 19859 RVA: 0x003B6154 File Offset: 0x003B4354
	public void UnregisterComponents<T>(IEnumerable<T> components, bool ignoreInverseColliders = false) where T : Component
	{
		foreach (T t in components)
		{
			if (ignoreInverseColliders)
			{
				this._compsToTurnOffWhoIgnoreInversedColliders.Remove(t);
			}
			else
			{
				this._componentsToTurnOff.Remove(t);
			}
		}
	}

	// Token: 0x06004D94 RID: 19860 RVA: 0x001ABA1E File Offset: 0x001A9C1E
	public static void SortComponentsToTurnOff(List<Component> componentsToTurnOff, Dictionary<Renderer, Bounds> cache = null)
	{
		DisablerCullingObject.dictionary_1 = cache;
		componentsToTurnOff.Sort(new Comparison<Component>(DisablerCullingObject.smethod_1));
		DisablerCullingObject.dictionary_1 = null;
	}

	// Token: 0x06004D95 RID: 19861 RVA: 0x003B61C0 File Offset: 0x003B43C0
	public static int smethod_0(Component component)
	{
		Type type = component.GetType();
		for (int i = 0; i < DisablerCullingObject.type_0.Length; i++)
		{
			Type type2 = DisablerCullingObject.type_0[i];
			if (type == type2 || type.IsSubclassOf(type2))
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06004D96 RID: 19862 RVA: 0x003B6204 File Offset: 0x003B4404
	public static int smethod_1(Component x, Component y)
	{
		int num = DisablerCullingObject.smethod_0(x);
		int num2 = DisablerCullingObject.smethod_0(y);
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		Renderer renderer = x as Renderer;
		Renderer renderer2 = y as Renderer;
		if (!(renderer == null) && !(renderer2 == null))
		{
			Bounds bounds;
			Vector3 vector = (DisablerCullingObject.dictionary_1 == null || !DisablerCullingObject.dictionary_1.TryGetValue(renderer, out bounds)) ? renderer.bounds.size : bounds.size;
			Bounds bounds2;
			Vector3 vector2 = (DisablerCullingObject.dictionary_1 == null || !DisablerCullingObject.dictionary_1.TryGetValue(renderer2, out bounds2)) ? renderer2.bounds.size : bounds2.size;
			float value = vector.x * vector.y * vector.z;
			return (vector2.x * vector2.y * vector2.z).CompareTo(value);
		}
		return 0;
	}

	// Token: 0x06004D97 RID: 19863 RVA: 0x001ABA3E File Offset: 0x001A9C3E
	public void SortComponentsToTurnOff()
	{
		DisablerCullingObject.SortComponentsToTurnOff(this._componentsToTurnOff, DisablerCullingObject.dictionary_0);
	}

	// Token: 0x06004D98 RID: 19864 RVA: 0x001ABA50 File Offset: 0x001A9C50
	public Bounds GetBounds()
	{
		return this._componentsBounds;
	}

	// Token: 0x040044B8 RID: 17592
	[SerializeField]
	protected List<Component> _componentsToTurnOff = new List<Component>();

	// Token: 0x040044B9 RID: 17593
	[SerializeField]
	protected List<Component> _compsToTurnOffWhoIgnoreInversedColliders = new List<Component>();

	// Token: 0x040044BA RID: 17594
	[HideInInspector]
	[SerializeField]
	private List<DisablerCullingObject.ComponentState> _componentsToTurnOffDefaultState;

	// Token: 0x040044BB RID: 17595
	[SerializeField]
	protected List<GameObject> _gameObjectsToTurnOff;

	// Token: 0x040044BC RID: 17596
	[SerializeField]
	protected Bounds _componentsBounds;

	// Token: 0x040044BD RID: 17597
	[SerializeField]
	public bool AllowLootCulling = true;

	// Token: 0x040044BE RID: 17598
	[Header("Performance:")]
	[SerializeField]
	private int _componentsSwitchPerFrameOnEnable = 25;

	// Token: 0x040044BF RID: 17599
	[SerializeField]
	private int _objectsSwitchPerFrameOnEnable = 25;

	// Token: 0x040044C0 RID: 17600
	[SerializeField]
	private int _componentsSwitchPerFrameOnDisable = 25;

	// Token: 0x040044C1 RID: 17601
	[SerializeField]
	private int _objectsSwitchPerFrameOnDisable = 25;

	// Token: 0x040044C2 RID: 17602
	[HideInInspector]
	public bool ExcludeLowPolyColliderLayer = true;

	// Token: 0x040044C3 RID: 17603
	[HideInInspector]
	public bool ExcludeDefaultLayerWithCollider;

	// Token: 0x040044C4 RID: 17604
	[HideInInspector]
	public bool ExcludeBallisticCollider;

	// Token: 0x040044C5 RID: 17605
	[HideInInspector]
	public bool IncludeInactive;

	// Token: 0x040044C6 RID: 17606
	[Header("View:")]
	public Color GizmosColor = new Color(0f, 1f, 0f, 0.16f);

	// Token: 0x040044C7 RID: 17607
	public Color GizmosInverseColor = new Color(1f, 0f, 0f, 0.1f);

	// Token: 0x040044C8 RID: 17608
	[SerializeField]
	private Color _unselectedGizmosColor = new Color(0.5f, 0.5f, 0.5f, 0.16f);

	// Token: 0x040044C9 RID: 17609
	private Stopwatch stopwatch_0 = new Stopwatch();

	// Token: 0x040044CA RID: 17610
	private IEnumerator ienumerator_0;

	// Token: 0x040044CB RID: 17611
	private IEnumerator ienumerator_1;

	// Token: 0x040044CC RID: 17612
	private static Dictionary<Renderer, Bounds> dictionary_0;

	// Token: 0x040044CD RID: 17613
	private bool bool_0;

	// Token: 0x040044CE RID: 17614
	private static Type[] type_0 = new Type[]
	{
		typeof(LODGroup),
		typeof(FogLight),
		typeof(BaseLight),
		typeof(Light),
		typeof(LampController),
		typeof(VolumetricLight),
		typeof(MeshRenderer)
	};

	// Token: 0x040044CF RID: 17615
	private static Dictionary<Renderer, Bounds> dictionary_1;

	// Token: 0x020025D8 RID: 9688
	[Serializable]
	public class ComponentState
	{
		// Token: 0x0400DE4D RID: 56909
		public Component component;

		// Token: 0x0400DE4E RID: 56910
		public bool isEnabled;
	}
}
