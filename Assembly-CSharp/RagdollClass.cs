using System;
using System.Collections;
using System.Collections.Generic;
using EFT;
using EFT.AssetsManager;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001CC9 RID: 7369
public class RagdollClass
{
	// Token: 0x170026D6 RID: 9942
	// (get) Token: 0x0600E156 RID: 57686 RVA: 0x0020DEAE File Offset: 0x0020C0AE
	public Rigidbody WeaponRigidbody
	{
		get
		{
			return this.Rigidbody_0;
		}
	}

	// Token: 0x0600E157 RID: 57687 RVA: 0x00599E50 File Offset: 0x00598050
	public RagdollClass(RigidbodySpawner[] rigidbodySpawners, CharacterJointSpawner[] jointSpawners, List<PlayerRigidbodySleepHierarchy> rigidbodySleepHierarchy, Vector3 velocity, float maxDepenetrationVelocity, CollisionDetectionMode collisionDetectionMode, MonoBehaviour owner, Func<bool, float, bool> checkCorpseIsStill, PlayerBody playerBody, Func<bool> isVisibleTest, Action onRigidbodyStopped, bool keepRigidbody, bool putToSleep)
	{
		this.RigidbodySpawner_0 = rigidbodySpawners;
		this.CharacterJointSpawner_0 = jointSpawners;
		this.List_0 = rigidbodySleepHierarchy;
		this.Vector3_0 = velocity;
		this.Float_0 = maxDepenetrationVelocity;
		this.CollisionDetectionMode_0 = collisionDetectionMode;
		this.MonoBehaviour_0 = owner;
		this.Func_0 = checkCorpseIsStill;
		this.Func_1 = isVisibleTest;
		this.Action_0 = onRigidbodyStopped;
		this.Bool_0 = keepRigidbody;
		this.Bool_1 = putToSleep;
		this.PlayerBody_0 = playerBody;
		this.Start();
	}

	// Token: 0x0600E158 RID: 57688 RVA: 0x00599ED0 File Offset: 0x005980D0
	public void Start()
	{
		GClass4062.ReleaseBeginSample("CorpseRagdoll.SpawnRigidbodies", "Start");
		CharacterJointSpawner[] characterJointSpawner_ = this.CharacterJointSpawner_0;
		for (int i = 0; i < characterJointSpawner_.Length; i++)
		{
			Joint joint = characterJointSpawner_[i].Create();
			joint.enablePreprocessing = false;
			ConfigurableJoint configurableJoint = joint as ConfigurableJoint;
			if (configurableJoint != null)
			{
				configurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
			}
			else
			{
				CharacterJoint characterJoint = joint as CharacterJoint;
				if (characterJoint != null)
				{
					characterJoint.enableProjection = true;
				}
			}
			joint.massScale = joint.connectedBody.mass / joint.GetComponent<Rigidbody>().mass;
			joint.connectedMassScale = 1f;
		}
		RigidbodySpawner[] rigidbodySpawner_ = this.RigidbodySpawner_0;
		for (int i = 0; i < rigidbodySpawner_.Length; i++)
		{
			Rigidbody rigidbody = rigidbodySpawner_[i].Create();
			Vector3 normalized = this.Vector3_0.normalized;
			this.Vector3_0 = (normalized.Equals(Vector3.up) ? normalized : Vector3.ClampMagnitude(this.Vector3_0, 2f));
			rigidbody.isKinematic = false;
			rigidbody.maxDepenetrationVelocity = this.Float_0;
			rigidbody.velocity = this.Vector3_0;
			rigidbody.collisionDetectionMode = this.CollisionDetectionMode_0;
			EFTPhysicsClass.GClass745.SupportRigidbody(rigidbody, 0f, null);
		}
		this.Bool_2 = false;
		if (this.Bool_1)
		{
			this.MonoBehaviour_0.StartCoroutine(this.method_0());
		}
		ArmorPlateCollider[] armorPlateColliders = this.PlayerBody_0.PlayerBones.ArmorPlateColliders;
		for (int i = 0; i < armorPlateColliders.Length; i++)
		{
			armorPlateColliders[i].gameObject.SetActive(false);
		}
	}

	// Token: 0x0600E159 RID: 57689 RVA: 0x0020DEB6 File Offset: 0x0020C0B6
	public IEnumerator method_0()
	{
		yield return null;
		this.method_7();
		yield return new WaitForSeconds(1f);
		bool arg = false;
		float num = 0f;
		do
		{
			this.method_7();
			int num2 = 0;
			using (List<PlayerRigidbodySleepHierarchy>.Enumerator enumerator = this.List_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.TryPutToSleep())
					{
						num2++;
					}
				}
			}
			arg = (num2 >= this.List_0.Count);
			yield return null;
			num += Time.deltaTime;
		}
		while (!this.Func_0(arg, num));
		foreach (RigidbodySpawner rigidbodySpawner in this.RigidbodySpawner_0)
		{
			this.method_1(rigidbodySpawner.Rigidbody);
		}
		this.method_5();
		this.Bool_2 = true;
		this.Action_0();
		while (this.PlayerBody_0 != null && this.Func_1 != null && this.Func_1())
		{
			yield return null;
		}
		if (this.PlayerBody_0 == null)
		{
			yield break;
		}
		this.method_2();
		if (!this.Bool_0)
		{
			foreach (CharacterJointSpawner characterJointSpawner in this.CharacterJointSpawner_0)
			{
				yield return null;
				characterJointSpawner.Remove();
				characterJointSpawner = null;
			}
			CharacterJointSpawner[] array = null;
			foreach (RigidbodySpawner rigidbodySpawner2 in this.RigidbodySpawner_0)
			{
				yield return null;
				rigidbodySpawner2.Remove();
				rigidbodySpawner2 = null;
			}
			RigidbodySpawner[] array2 = null;
			yield return null;
			this.ClearWeapon();
		}
		yield break;
	}

	// Token: 0x0600E15A RID: 57690 RVA: 0x0059A03C File Offset: 0x0059823C
	public void ForceStopRigidBody()
	{
		foreach (RigidbodySpawner rigidbodySpawner in this.RigidbodySpawner_0)
		{
			this.method_1(rigidbodySpawner.Rigidbody);
		}
		this.method_5();
		this.Bool_2 = true;
		this.Action_0();
		this.method_2();
	}

	// Token: 0x0600E15B RID: 57691 RVA: 0x0059A08C File Offset: 0x0059828C
	public void WakeUp()
	{
		if (this.Bool_2)
		{
			return;
		}
		foreach (PlayerRigidbodySleepHierarchy playerRigidbodySleepHierarchy in this.List_0)
		{
			playerRigidbodySleepHierarchy.WakeUp();
		}
	}

	// Token: 0x0600E15C RID: 57692 RVA: 0x0020DEC5 File Offset: 0x0020C0C5
	public void method_1(Rigidbody rigidbody)
	{
		EFTPhysicsClass.GClass745.UnsupportRigidbody(rigidbody);
		rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
		rigidbody.isKinematic = true;
	}

	// Token: 0x0600E15D RID: 57693 RVA: 0x0059A0E8 File Offset: 0x005982E8
	public void method_2()
	{
		for (int i = 0; i < this.CharacterJointSpawner_0.Length; i++)
		{
			CharacterJointSpawner characterJointSpawner = this.CharacterJointSpawner_0[i];
			if (characterJointSpawner.connectedBody != null)
			{
				characterJointSpawner.transform.position = characterJointSpawner.connectedBody.transform.TransformPoint(characterJointSpawner.connectedAnchor);
			}
		}
	}

	// Token: 0x0600E15E RID: 57694 RVA: 0x0059A140 File Offset: 0x00598340
	public void AttachWeapon(Rigidbody weaponRigidbody, GameObject playerGameObject, PlayerBones playerBones, TransformLinks links, bool fixedHinge, Vector3 velocity)
	{
		if (weaponRigidbody == null)
		{
			return;
		}
		this.Rigidbody_0 = weaponRigidbody;
		Transform transform = links.GetTransform(ECharacterWeaponBones.weapon_R_IK_marker);
		Transform rightPalm = playerBones.RightPalm;
		weaponRigidbody.transform.SetPositionAndRotation(rightPalm.position, rightPalm.rotation);
		Quaternion rhs = Quaternion.Inverse(transform.rotation) * rightPalm.rotation;
		weaponRigidbody.transform.rotation *= rhs;
		weaponRigidbody.transform.position += rightPalm.position - transform.position;
		weaponRigidbody.mass = (float)(fixedHinge ? 2 : 1);
		weaponRigidbody.maxDepenetrationVelocity = EFTHardSettings.Instance.CorpseMaxDepenetrationVelocity;
		weaponRigidbody.velocity = velocity;
		RigidbodySpawner rigidbodySpawner = fixedHinge ? playerBones.Forearms[1].GetComponent<RigidbodySpawner>() : playerGameObject.GetComponentInChildren<RigidbodySpawner>();
		this.Joint_0 = (fixedHinge ? this.method_3(weaponRigidbody.gameObject, rigidbodySpawner.Rigidbody) : this.method_4(weaponRigidbody.gameObject, rigidbodySpawner.Rigidbody, weaponRigidbody.transform.InverseTransformPoint(links.GetTransform(ECharacterWeaponBones.HumanRPalm).position) + new Vector3(0f, 0.1f, -0.1f), new Vector3(-0.215f, 0.164f, -0.159f)));
		weaponRigidbody.collisionDetectionMode = this.CollisionDetectionMode_0;
		EFTPhysicsClass.GClass745.SupportRigidbody(weaponRigidbody, 0f, null);
	}

	// Token: 0x0600E15F RID: 57695 RVA: 0x0059A2AC File Offset: 0x005984AC
	public Joint method_3(GameObject body, Rigidbody connectedBody)
	{
		FixedJoint fixedJoint = body.AddComponent<FixedJoint>();
		fixedJoint.connectedBody = connectedBody;
		fixedJoint.massScale = fixedJoint.connectedBody.mass / fixedJoint.GetComponent<Rigidbody>().mass;
		fixedJoint.connectedMassScale = 1f;
		fixedJoint.enablePreprocessing = false;
		return fixedJoint;
	}

	// Token: 0x0600E160 RID: 57696 RVA: 0x0059A2F8 File Offset: 0x005984F8
	public Joint method_4(GameObject body, Rigidbody connectedBody, Vector3 p1, Vector3 p2)
	{
		SpringJoint springJoint = body.AddComponent<SpringJoint>();
		springJoint.autoConfigureConnectedAnchor = false;
		springJoint.anchor = p1;
		springJoint.connectedAnchor = p2;
		springJoint.connectedBody = connectedBody;
		springJoint.enableCollision = true;
		springJoint.spring = 33f;
		springJoint.damper = 3f;
		springJoint.massScale = springJoint.connectedBody.mass / springJoint.GetComponent<Rigidbody>().mass;
		springJoint.connectedMassScale = 1f;
		springJoint.enablePreprocessing = false;
		return springJoint;
	}

	// Token: 0x0600E161 RID: 57697 RVA: 0x0020DEDB File Offset: 0x0020C0DB
	public void method_5()
	{
		if (this.Rigidbody_0 != null)
		{
			this.method_1(this.Rigidbody_0);
		}
	}

	// Token: 0x0600E162 RID: 57698 RVA: 0x0020DEF7 File Offset: 0x0020C0F7
	public void ClearWeapon()
	{
		if (this.Joint_0 != null)
		{
			UnityEngine.Object.Destroy(this.Joint_0);
		}
		if (this.Rigidbody_0 != null)
		{
			UnityEngine.Object.Destroy(this.Rigidbody_0);
		}
	}

	// Token: 0x0600E163 RID: 57699 RVA: 0x0059A378 File Offset: 0x00598578
	public bool method_6(Collider collider, out RigidbodySpawner rigidbodySpawner)
	{
		if (collider != null)
		{
			for (int i = 0; i < this.RigidbodySpawner_0.Length; i++)
			{
				RigidbodySpawner rigidbodySpawner2 = this.RigidbodySpawner_0[i];
				if (rigidbodySpawner2.GetComponent<Collider>() == collider)
				{
					rigidbodySpawner = rigidbodySpawner2;
					return true;
				}
			}
		}
		rigidbodySpawner = null;
		return false;
	}

	// Token: 0x0600E164 RID: 57700 RVA: 0x0059A3C4 File Offset: 0x005985C4
	public void ApplyImpulse(Collider collider, Vector3 direction, Vector3 point, float thrust)
	{
		RigidbodySpawner rigidbodySpawner_;
		if (this.method_6(collider, out rigidbodySpawner_))
		{
			this.Bool_3 = true;
			this.RigidbodySpawner_1 = rigidbodySpawner_;
			this.Vector3_1 = direction;
			this.Vector3_2 = point;
			this.Float_1 = thrust;
		}
	}

	// Token: 0x0600E165 RID: 57701 RVA: 0x0020DF2B File Offset: 0x0020C12B
	public void method_7()
	{
		if (this.Bool_3)
		{
			this.Bool_3 = false;
			this.method_8(this.RigidbodySpawner_1.Rigidbody, this.Vector3_1, this.Vector3_2, this.Float_1);
		}
	}

	// Token: 0x0600E166 RID: 57702 RVA: 0x0020DF5F File Offset: 0x0020C15F
	public void method_8(Rigidbody rigidbody, Vector3 direction, Vector3 point, float thrust)
	{
		rigidbody.AddForceAtPosition(direction * thrust, point, ForceMode.Impulse);
	}

	// Token: 0x0400AA23 RID: 43555
	[NonSerialized]
	public RigidbodySpawner[] RigidbodySpawner_0;

	// Token: 0x0400AA24 RID: 43556
	[NonSerialized]
	public CharacterJointSpawner[] CharacterJointSpawner_0;

	// Token: 0x0400AA25 RID: 43557
	[NonSerialized]
	public List<PlayerRigidbodySleepHierarchy> List_0;

	// Token: 0x0400AA26 RID: 43558
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400AA27 RID: 43559
	[NonSerialized]
	public CollisionDetectionMode CollisionDetectionMode_0;

	// Token: 0x0400AA28 RID: 43560
	[NonSerialized]
	public MonoBehaviour MonoBehaviour_0;

	// Token: 0x0400AA29 RID: 43561
	[NonSerialized]
	public Func<bool, float, bool> Func_0;

	// Token: 0x0400AA2A RID: 43562
	[NonSerialized]
	public Action Action_0;

	// Token: 0x0400AA2B RID: 43563
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400AA2C RID: 43564
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400AA2D RID: 43565
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400AA2E RID: 43566
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400AA2F RID: 43567
	[CanBeNull]
	[NonSerialized]
	public Func<bool> Func_1;

	// Token: 0x0400AA30 RID: 43568
	[NonSerialized]
	public Rigidbody Rigidbody_0;

	// Token: 0x0400AA31 RID: 43569
	[NonSerialized]
	public Joint Joint_0;

	// Token: 0x0400AA32 RID: 43570
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400AA33 RID: 43571
	[NonSerialized]
	public RigidbodySpawner RigidbodySpawner_1;

	// Token: 0x0400AA34 RID: 43572
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x0400AA35 RID: 43573
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x0400AA36 RID: 43574
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400AA37 RID: 43575
	[NonSerialized]
	public PlayerBody PlayerBody_0;
}
