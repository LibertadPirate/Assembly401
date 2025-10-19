using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000712 RID: 1810
public class PlayerAnimationTest : MonoBehaviour
{
	// Token: 0x06003B93 RID: 15251 RVA: 0x0035EE58 File Offset: 0x0035D058
	public void Awake()
	{
		for (int i = 0; i < this._count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._playerPrefab);
			this.method_0(gameObject);
			gameObject.SetActive(true);
			Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
			this.list_0.Add(componentInChildren);
			gameObject.transform.position = Vector3.Lerp(Vector3.zero, new Vector3(0f, 0f, (float)this._count), (float)(i + 1) / (float)this._count);
		}
	}

	// Token: 0x06003B94 RID: 15252 RVA: 0x0035EEDC File Offset: 0x0035D0DC
	public void method_0(GameObject gameObject)
	{
		UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<CharacterJoint>());
		UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<Collider>());
		UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<Rigidbody>());
		UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<FullBodyBipedIK>());
		UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<SolverManager>());
		UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<GrounderFBBIK>());
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			this.method_0(gameObject.transform.GetChild(i).gameObject);
		}
	}

	// Token: 0x06003B95 RID: 15253 RVA: 0x0035EF58 File Offset: 0x0035D158
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			if (this.bool_0)
			{
				this.method_2();
			}
			else
			{
				this.method_1();
			}
			this.bool_0 = !this.bool_0;
		}
		if (Input.GetKeyDown(KeyCode.Backspace) || this.bool_1)
		{
			foreach (Animator animator in this.list_0)
			{
				animator.SetFloat("Direct_X", UnityEngine.Random.value);
			}
			this.bool_1 = true;
		}
	}

	// Token: 0x06003B96 RID: 15254 RVA: 0x0035EFF8 File Offset: 0x0035D1F8
	public void method_1()
	{
		foreach (Animator animator in this.list_0)
		{
			animator.SetBool("Inert", true);
			animator.SetBool("Sprint", false);
			animator.SetFloat("Speed", 1f);
		}
	}

	// Token: 0x06003B97 RID: 15255 RVA: 0x0035F06C File Offset: 0x0035D26C
	public void method_2()
	{
		foreach (Animator animator in this.list_0)
		{
			animator.SetBool("Inert", false);
		}
	}

	// Token: 0x0400311C RID: 12572
	[SerializeField]
	private GameObject _playerPrefab;

	// Token: 0x0400311D RID: 12573
	[SerializeField]
	private int _count = 20;

	// Token: 0x0400311E RID: 12574
	private List<Animator> list_0 = new List<Animator>();

	// Token: 0x0400311F RID: 12575
	private bool bool_0;

	// Token: 0x04003120 RID: 12576
	private bool bool_1;
}
