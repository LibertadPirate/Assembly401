using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020008CA RID: 2250
public class CollimatorSight : MonoBehaviour
{
	// Token: 0x140000E8 RID: 232
	// (add) Token: 0x060048F2 RID: 18674 RVA: 0x0039C720 File Offset: 0x0039A920
	// (remove) Token: 0x060048F3 RID: 18675 RVA: 0x0039C754 File Offset: 0x0039A954
	public static event Action<CollimatorSight> OnCollimatorEnabled
	{
		[CompilerGenerated]
		add
		{
			Action<CollimatorSight> action = CollimatorSight.action_0;
			Action<CollimatorSight> action2;
			do
			{
				action2 = action;
				Action<CollimatorSight> value2 = (Action<CollimatorSight>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<CollimatorSight>>(ref CollimatorSight.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CollimatorSight> action = CollimatorSight.action_0;
			Action<CollimatorSight> action2;
			do
			{
				action2 = action;
				Action<CollimatorSight> value2 = (Action<CollimatorSight>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<CollimatorSight>>(ref CollimatorSight.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000E9 RID: 233
	// (add) Token: 0x060048F4 RID: 18676 RVA: 0x0039C788 File Offset: 0x0039A988
	// (remove) Token: 0x060048F5 RID: 18677 RVA: 0x0039C7BC File Offset: 0x0039A9BC
	public static event Action<CollimatorSight> OnCollimatorDisabled
	{
		[CompilerGenerated]
		add
		{
			Action<CollimatorSight> action = CollimatorSight.action_1;
			Action<CollimatorSight> action2;
			do
			{
				action2 = action;
				Action<CollimatorSight> value2 = (Action<CollimatorSight>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<CollimatorSight>>(ref CollimatorSight.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CollimatorSight> action = CollimatorSight.action_1;
			Action<CollimatorSight> action2;
			do
			{
				action2 = action;
				Action<CollimatorSight> value2 = (Action<CollimatorSight>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<CollimatorSight>>(ref CollimatorSight.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000EA RID: 234
	// (add) Token: 0x060048F6 RID: 18678 RVA: 0x0039C7F0 File Offset: 0x0039A9F0
	// (remove) Token: 0x060048F7 RID: 18679 RVA: 0x0039C824 File Offset: 0x0039AA24
	public static event Action<CollimatorSight> OnCollimatorUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<CollimatorSight> action = CollimatorSight.action_2;
			Action<CollimatorSight> action2;
			do
			{
				action2 = action;
				Action<CollimatorSight> value2 = (Action<CollimatorSight>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<CollimatorSight>>(ref CollimatorSight.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CollimatorSight> action = CollimatorSight.action_2;
			Action<CollimatorSight> action2;
			do
			{
				action2 = action;
				Action<CollimatorSight> value2 = (Action<CollimatorSight>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<CollimatorSight>>(ref CollimatorSight.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x060048F8 RID: 18680 RVA: 0x001A85E6 File Offset: 0x001A67E6
	public void Awake()
	{
		this.CollimatorMeshRenderer = base.GetComponent<MeshRenderer>();
		this.CollimatorMaterial = this.CollimatorMeshRenderer.sharedMaterial;
	}

	// Token: 0x060048F9 RID: 18681 RVA: 0x001A8605 File Offset: 0x001A6805
	public void OnEnable()
	{
		Action<CollimatorSight> action = CollimatorSight.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x060048FA RID: 18682 RVA: 0x001A8617 File Offset: 0x001A6817
	public void OnDisable()
	{
		Action<CollimatorSight> action = CollimatorSight.action_1;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x060048FB RID: 18683 RVA: 0x001A8629 File Offset: 0x001A6829
	public void LookAt(Vector3 point, Vector3 worldUp)
	{
		base.transform.LookAt(point, worldUp);
		base.transform.localRotation *= CollimatorSight.quaternion_0;
		Action<CollimatorSight> action = CollimatorSight.action_2;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x04003E83 RID: 16003
	[CompilerGenerated]
	private static Action<CollimatorSight> action_0;

	// Token: 0x04003E84 RID: 16004
	[CompilerGenerated]
	private static Action<CollimatorSight> action_1;

	// Token: 0x04003E85 RID: 16005
	[CompilerGenerated]
	private static Action<CollimatorSight> action_2;

	// Token: 0x04003E86 RID: 16006
	private static readonly Quaternion quaternion_0 = Quaternion.Euler(-90f, 0f, 0f);

	// Token: 0x04003E87 RID: 16007
	public MeshRenderer CollimatorMeshRenderer;

	// Token: 0x04003E88 RID: 16008
	public Material CollimatorMaterial;
}
