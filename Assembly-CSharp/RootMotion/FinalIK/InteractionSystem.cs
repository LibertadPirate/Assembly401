using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE4 RID: 3556
	[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction System")]
	public class InteractionSystem : MonoBehaviour
	{
		// Token: 0x06006E10 RID: 28176 RVA: 0x001C1629 File Offset: 0x001BF829
		[ContextMenu("TUTORIAL VIDEO (PART 1: BASICS)")]
		public void method_0()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=r5jiZnsDH3M");
		}

		// Token: 0x06006E11 RID: 28177 RVA: 0x001C1635 File Offset: 0x001BF835
		[ContextMenu("TUTORIAL VIDEO (PART 2: PICKING UP...)")]
		public void method_1()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=eP9-zycoHLk");
		}

		// Token: 0x06006E12 RID: 28178 RVA: 0x001C1641 File Offset: 0x001BF841
		[ContextMenu("TUTORIAL VIDEO (PART 3: ANIMATION)")]
		public void method_2()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=sQfB2RcT1T4&index=14&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06006E13 RID: 28179 RVA: 0x001C164D File Offset: 0x001BF84D
		[ContextMenu("TUTORIAL VIDEO (PART 4: TRIGGERS)")]
		public void method_3()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06006E14 RID: 28180 RVA: 0x001C1659 File Offset: 0x001BF859
		[ContextMenu("Support Group")]
		public void method_4()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006E15 RID: 28181 RVA: 0x001C1665 File Offset: 0x001BF865
		[ContextMenu("Asset Store Thread")]
		public void method_5()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06006E16 RID: 28182 RVA: 0x00441B90 File Offset: 0x0043FD90
		public bool inInteraction
		{
			get
			{
				if (!this.method_15(true))
				{
					return false;
				}
				for (int i = 0; i < this.interactionEffectors.Length; i++)
				{
					if (this.interactionEffectors[i].inInteraction && !this.interactionEffectors[i].isPaused)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06006E17 RID: 28183 RVA: 0x00441BDC File Offset: 0x0043FDDC
		public bool IsInInteraction(FullBodyBipedEffector effectorType)
		{
			if (!this.method_15(true))
			{
				return false;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].effectorType == effectorType)
				{
					return this.interactionEffectors[i].inInteraction && !this.interactionEffectors[i].isPaused;
				}
			}
			return false;
		}

		// Token: 0x06006E18 RID: 28184 RVA: 0x00441C3C File Offset: 0x0043FE3C
		public bool IsPaused(FullBodyBipedEffector effectorType)
		{
			if (!this.method_15(true))
			{
				return false;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].effectorType == effectorType)
				{
					return this.interactionEffectors[i].inInteraction && this.interactionEffectors[i].isPaused;
				}
			}
			return false;
		}

		// Token: 0x06006E19 RID: 28185 RVA: 0x00441C9C File Offset: 0x0043FE9C
		public bool IsPaused()
		{
			if (!this.method_15(true))
			{
				return false;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].inInteraction && this.interactionEffectors[i].isPaused)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006E1A RID: 28186 RVA: 0x00441CE8 File Offset: 0x0043FEE8
		public bool IsInSync()
		{
			if (!this.method_15(true))
			{
				return false;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].isPaused)
				{
					for (int j = 0; j < this.interactionEffectors.Length; j++)
					{
						if (j != i && this.interactionEffectors[j].inInteraction && !this.interactionEffectors[j].isPaused)
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06006E1B RID: 28187 RVA: 0x00441D5C File Offset: 0x0043FF5C
		public bool StartInteraction(FullBodyBipedEffector effectorType, InteractionObject interactionObject, bool interrupt)
		{
			if (!this.method_15(true))
			{
				return false;
			}
			if (interactionObject == null)
			{
				return false;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].effectorType == effectorType)
				{
					return this.interactionEffectors[i].Start(interactionObject, this.targetTag, this.fadeInTime, interrupt);
				}
			}
			return false;
		}

		// Token: 0x06006E1C RID: 28188 RVA: 0x00441DC4 File Offset: 0x0043FFC4
		public bool PauseInteraction(FullBodyBipedEffector effectorType)
		{
			if (!this.method_15(true))
			{
				return false;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].effectorType == effectorType)
				{
					return this.interactionEffectors[i].Pause();
				}
			}
			return false;
		}

		// Token: 0x06006E1D RID: 28189 RVA: 0x00441E10 File Offset: 0x00440010
		public bool ResumeInteraction(FullBodyBipedEffector effectorType)
		{
			if (!this.method_15(true))
			{
				return false;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].effectorType == effectorType)
				{
					return this.interactionEffectors[i].Resume();
				}
			}
			return false;
		}

		// Token: 0x06006E1E RID: 28190 RVA: 0x00441E5C File Offset: 0x0044005C
		public bool StopInteraction(FullBodyBipedEffector effectorType)
		{
			if (!this.method_15(true))
			{
				return false;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].effectorType == effectorType)
				{
					return this.interactionEffectors[i].Stop();
				}
			}
			return false;
		}

		// Token: 0x06006E1F RID: 28191 RVA: 0x00441EA8 File Offset: 0x004400A8
		public void PauseAll()
		{
			if (!this.method_15(true))
			{
				return;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				this.interactionEffectors[i].Pause();
			}
		}

		// Token: 0x06006E20 RID: 28192 RVA: 0x00441EE0 File Offset: 0x004400E0
		public void ResumeAll()
		{
			if (!this.method_15(true))
			{
				return;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				this.interactionEffectors[i].Resume();
			}
		}

		// Token: 0x06006E21 RID: 28193 RVA: 0x00441F18 File Offset: 0x00440118
		public void StopAll()
		{
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				this.interactionEffectors[i].Stop();
			}
		}

		// Token: 0x06006E22 RID: 28194 RVA: 0x00441F48 File Offset: 0x00440148
		public InteractionObject GetInteractionObject(FullBodyBipedEffector effectorType)
		{
			if (!this.method_15(true))
			{
				return null;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].effectorType == effectorType)
				{
					return this.interactionEffectors[i].interactionObject;
				}
			}
			return null;
		}

		// Token: 0x06006E23 RID: 28195 RVA: 0x00441F94 File Offset: 0x00440194
		public float GetProgress(FullBodyBipedEffector effectorType)
		{
			if (!this.method_15(true))
			{
				return 0f;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].effectorType == effectorType)
				{
					return this.interactionEffectors[i].progress;
				}
			}
			return 0f;
		}

		// Token: 0x06006E24 RID: 28196 RVA: 0x00441FE8 File Offset: 0x004401E8
		public float GetMinActiveProgress()
		{
			if (!this.method_15(true))
			{
				return 0f;
			}
			float num = 1f;
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				if (this.interactionEffectors[i].inInteraction)
				{
					float progress = this.interactionEffectors[i].progress;
					if (progress > 0f && progress < num)
					{
						num = progress;
					}
				}
			}
			return num;
		}

		// Token: 0x06006E25 RID: 28197 RVA: 0x0044204C File Offset: 0x0044024C
		public bool TriggerInteraction(int index, bool interrupt)
		{
			if (!this.method_15(true))
			{
				return false;
			}
			if (!this.method_16(index))
			{
				return false;
			}
			bool result = true;
			InteractionTrigger.Range range = this.triggersInRange[index].ranges[this.bestRangeIndexes[index]];
			for (int i = 0; i < range.interactions.Length; i++)
			{
				for (int j = 0; j < range.interactions[i].effectors.Length; j++)
				{
					if (!this.StartInteraction(range.interactions[i].effectors[j], range.interactions[i].interactionObject, interrupt))
					{
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x06006E26 RID: 28198 RVA: 0x004420E8 File Offset: 0x004402E8
		public bool TriggerInteraction(int index, bool interrupt, out InteractionObject interactionObject)
		{
			interactionObject = null;
			if (!this.method_15(true))
			{
				return false;
			}
			if (!this.method_16(index))
			{
				return false;
			}
			bool result = true;
			InteractionTrigger.Range range = this.triggersInRange[index].ranges[this.bestRangeIndexes[index]];
			for (int i = 0; i < range.interactions.Length; i++)
			{
				for (int j = 0; j < range.interactions[i].effectors.Length; j++)
				{
					interactionObject = range.interactions[i].interactionObject;
					if (!this.StartInteraction(range.interactions[i].effectors[j], interactionObject, interrupt))
					{
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x06006E27 RID: 28199 RVA: 0x00442188 File Offset: 0x00440388
		public bool TriggerInteraction(int index, bool interrupt, out InteractionTarget interactionTarget)
		{
			interactionTarget = null;
			if (!this.method_15(true))
			{
				return false;
			}
			if (!this.method_16(index))
			{
				return false;
			}
			bool result = true;
			InteractionTrigger.Range range = this.triggersInRange[index].ranges[this.bestRangeIndexes[index]];
			for (int i = 0; i < range.interactions.Length; i++)
			{
				for (int j = 0; j < range.interactions[i].effectors.Length; j++)
				{
					InteractionObject interactionObject = range.interactions[i].interactionObject;
					Transform target = interactionObject.GetTarget(range.interactions[i].effectors[j], base.tag);
					if (target != null)
					{
						interactionTarget = target.GetComponent<InteractionTarget>();
					}
					if (!this.StartInteraction(range.interactions[i].effectors[j], interactionObject, interrupt))
					{
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x06006E28 RID: 28200 RVA: 0x0044225C File Offset: 0x0044045C
		public InteractionTrigger.Range GetClosestInteractionRange()
		{
			if (!this.method_15(true))
			{
				return null;
			}
			int closestTriggerIndex = this.GetClosestTriggerIndex();
			if (closestTriggerIndex >= 0 && closestTriggerIndex < this.triggersInRange.Count)
			{
				return this.triggersInRange[closestTriggerIndex].ranges[this.bestRangeIndexes[closestTriggerIndex]];
			}
			return null;
		}

		// Token: 0x06006E29 RID: 28201 RVA: 0x004422B0 File Offset: 0x004404B0
		public InteractionObject GetClosestInteractionObjectInRange()
		{
			InteractionTrigger.Range closestInteractionRange = this.GetClosestInteractionRange();
			if (closestInteractionRange == null)
			{
				return null;
			}
			return closestInteractionRange.interactions[0].interactionObject;
		}

		// Token: 0x06006E2A RID: 28202 RVA: 0x004422D8 File Offset: 0x004404D8
		public InteractionTarget GetClosestInteractionTargetInRange()
		{
			InteractionTrigger.Range closestInteractionRange = this.GetClosestInteractionRange();
			if (closestInteractionRange == null)
			{
				return null;
			}
			return closestInteractionRange.interactions[0].interactionObject.GetTarget(closestInteractionRange.interactions[0].effectors[0], this);
		}

		// Token: 0x06006E2B RID: 28203 RVA: 0x00442314 File Offset: 0x00440514
		public InteractionObject[] GetClosestInteractionObjectsInRange()
		{
			InteractionTrigger.Range closestInteractionRange = this.GetClosestInteractionRange();
			if (closestInteractionRange == null)
			{
				return new InteractionObject[0];
			}
			InteractionObject[] array = new InteractionObject[closestInteractionRange.interactions.Length];
			for (int i = 0; i < closestInteractionRange.interactions.Length; i++)
			{
				array[i] = closestInteractionRange.interactions[i].interactionObject;
			}
			return array;
		}

		// Token: 0x06006E2C RID: 28204 RVA: 0x00442364 File Offset: 0x00440564
		public InteractionTarget[] GetClosestInteractionTargetsInRange()
		{
			InteractionTrigger.Range closestInteractionRange = this.GetClosestInteractionRange();
			if (closestInteractionRange == null)
			{
				return new InteractionTarget[0];
			}
			List<InteractionTarget> list = new List<InteractionTarget>();
			foreach (InteractionTrigger.Range.Interaction interaction in closestInteractionRange.interactions)
			{
				foreach (FullBodyBipedEffector effectorType in interaction.effectors)
				{
					list.Add(interaction.interactionObject.GetTarget(effectorType, this));
				}
			}
			return list.ToArray();
		}

		// Token: 0x06006E2D RID: 28205 RVA: 0x004423E0 File Offset: 0x004405E0
		public bool TriggerEffectorsReady(int index)
		{
			if (!this.method_15(true))
			{
				return false;
			}
			if (!this.method_16(index))
			{
				return false;
			}
			for (int i = 0; i < this.triggersInRange[index].ranges.Length; i++)
			{
				InteractionTrigger.Range range = this.triggersInRange[index].ranges[i];
				for (int j = 0; j < range.interactions.Length; j++)
				{
					for (int k = 0; k < range.interactions[j].effectors.Length; k++)
					{
						if (this.IsInInteraction(range.interactions[j].effectors[k]))
						{
							return false;
						}
					}
				}
				for (int l = 0; l < range.interactions.Length; l++)
				{
					for (int m = 0; m < range.interactions[l].effectors.Length; m++)
					{
						if (this.IsPaused(range.interactions[l].effectors[m]))
						{
							for (int n = 0; n < range.interactions[l].effectors.Length; n++)
							{
								if (n != m && !this.IsPaused(range.interactions[l].effectors[n]))
								{
									return false;
								}
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06006E2E RID: 28206 RVA: 0x00442518 File Offset: 0x00440718
		public InteractionTrigger.Range GetTriggerRange(int index)
		{
			if (!this.method_15(true))
			{
				return null;
			}
			if (index >= 0 && index < this.bestRangeIndexes.Count)
			{
				return this.triggersInRange[index].ranges[this.bestRangeIndexes[index]];
			}
			GClass1465.Log("Index out of range.", base.transform, false);
			return null;
		}

		// Token: 0x06006E2F RID: 28207 RVA: 0x00442574 File Offset: 0x00440774
		public int GetClosestTriggerIndex()
		{
			if (!this.method_15(true))
			{
				return -1;
			}
			if (this.triggersInRange.Count == 0)
			{
				return -1;
			}
			if (this.triggersInRange.Count == 1)
			{
				return 0;
			}
			int result = -1;
			float num = float.PositiveInfinity;
			for (int i = 0; i < this.triggersInRange.Count; i++)
			{
				if (this.triggersInRange[i] != null)
				{
					float num2 = Vector3.SqrMagnitude(this.triggersInRange[i].transform.position - base.transform.position);
					if (num2 < num)
					{
						result = i;
						num = num2;
					}
				}
			}
			return result;
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06006E30 RID: 28208 RVA: 0x001C1671 File Offset: 0x001BF871
		public FullBodyBipedIK ik
		{
			get
			{
				return this.fullBody;
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06006E31 RID: 28209 RVA: 0x001C1679 File Offset: 0x001BF879
		// (set) Token: 0x06006E32 RID: 28210 RVA: 0x001C1681 File Offset: 0x001BF881
		public List<InteractionTrigger> triggersInRange { get; set; }

		// Token: 0x06006E33 RID: 28211 RVA: 0x00442614 File Offset: 0x00440814
		public virtual void Start()
		{
			if (this.fullBody == null)
			{
				this.fullBody = base.GetComponent<FullBodyBipedIK>();
			}
			if (this.fullBody == null)
			{
				GClass1465.Log("InteractionSystem can not find a FullBodyBipedIK component", base.transform, false);
				return;
			}
			IKSolverFullBodyBiped solver = this.fullBody.solver;
			solver.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Combine(solver.OnPreUpdate, new IKSolver.GDelegate47(this.method_13));
			IKSolverFullBodyBiped solver2 = this.fullBody.solver;
			solver2.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.GDelegate47(this.method_14));
			this.OnInteractionStart = (InteractionSystem.GDelegate49)Delegate.Combine(this.OnInteractionStart, new InteractionSystem.GDelegate49(this.method_9));
			this.OnInteractionPause = (InteractionSystem.GDelegate49)Delegate.Combine(this.OnInteractionPause, new InteractionSystem.GDelegate49(this.method_6));
			this.OnInteractionResume = (InteractionSystem.GDelegate49)Delegate.Combine(this.OnInteractionResume, new InteractionSystem.GDelegate49(this.method_7));
			this.OnInteractionStop = (InteractionSystem.GDelegate49)Delegate.Combine(this.OnInteractionStop, new InteractionSystem.GDelegate49(this.method_8));
			InteractionEffector[] array = this.interactionEffectors;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Initiate(this);
			}
			this.triggersInRange = new List<InteractionTrigger>();
			this.c = base.GetComponent<Collider>();
			this.method_12();
			this.initiated = true;
		}

		// Token: 0x06006E34 RID: 28212 RVA: 0x001C168A File Offset: 0x001BF88A
		public void method_6(FullBodyBipedEffector effector, InteractionObject interactionObject)
		{
			this.lookAt.isPaused = true;
		}

		// Token: 0x06006E35 RID: 28213 RVA: 0x001C1698 File Offset: 0x001BF898
		public void method_7(FullBodyBipedEffector effector, InteractionObject interactionObject)
		{
			this.lookAt.isPaused = false;
		}

		// Token: 0x06006E36 RID: 28214 RVA: 0x001C16A6 File Offset: 0x001BF8A6
		public void method_8(FullBodyBipedEffector effector, InteractionObject interactionObject)
		{
			this.lookAt.isPaused = false;
		}

		// Token: 0x06006E37 RID: 28215 RVA: 0x001C16B4 File Offset: 0x001BF8B4
		public void method_9(FullBodyBipedEffector effector, InteractionObject interactionObject)
		{
			this.lookAt.Look(interactionObject.lookAtTarget, Time.time + interactionObject.length * 0.5f);
		}

		// Token: 0x06006E38 RID: 28216 RVA: 0x00442780 File Offset: 0x00440980
		public void OnTriggerEnter(Collider c)
		{
			if (this.fullBody == null)
			{
				return;
			}
			InteractionTrigger component = c.GetComponent<InteractionTrigger>();
			if (this.inContact.Contains(component))
			{
				return;
			}
			this.inContact.Add(component);
		}

		// Token: 0x06006E39 RID: 28217 RVA: 0x004427C0 File Offset: 0x004409C0
		public void OnTriggerExit(Collider c)
		{
			if (this.fullBody == null)
			{
				return;
			}
			InteractionTrigger component = c.GetComponent<InteractionTrigger>();
			this.inContact.Remove(component);
		}

		// Token: 0x06006E3A RID: 28218 RVA: 0x004427F0 File Offset: 0x004409F0
		public bool method_10(int index, out int bestRangeIndex)
		{
			bestRangeIndex = -1;
			if (!this.method_15(true))
			{
				return false;
			}
			if (index < 0 || index >= this.inContact.Count)
			{
				GClass1465.Log("Index out of range.", base.transform, false);
				return false;
			}
			if (this.inContact[index] == null)
			{
				GClass1465.Log("The InteractionTrigger in the list 'inContact' has been destroyed", base.transform, false);
				return false;
			}
			bestRangeIndex = this.inContact[index].GetBestRangeIndex(base.transform, this.FPSCamera, this.raycastHit);
			return bestRangeIndex != -1;
		}

		// Token: 0x06006E3B RID: 28219 RVA: 0x001C16D9 File Offset: 0x001BF8D9
		public void OnDrawGizmosSelected()
		{
			if (Application.isPlaying)
			{
				return;
			}
			if (this.fullBody == null)
			{
				this.fullBody = base.GetComponent<FullBodyBipedIK>();
			}
			if (this.characterCollider == null)
			{
				this.characterCollider = base.GetComponent<Collider>();
			}
		}

		// Token: 0x06006E3C RID: 28220 RVA: 0x00442884 File Offset: 0x00440A84
		public void Update()
		{
			if (this.fullBody == null)
			{
				return;
			}
			this.method_12();
			this.method_11();
			this.triggersInRange.Clear();
			this.bestRangeIndexes.Clear();
			for (int i = 0; i < this.inContact.Count; i++)
			{
				int item = -1;
				if (this.inContact[i] != null && this.inContact[i].gameObject.activeInHierarchy && this.inContact[i].enabled && this.method_10(i, out item))
				{
					this.triggersInRange.Add(this.inContact[i]);
					this.bestRangeIndexes.Add(item);
				}
			}
			this.lookAt.Update();
		}

		// Token: 0x06006E3D RID: 28221 RVA: 0x00442958 File Offset: 0x00440B58
		public void method_11()
		{
			if (this.camRaycastLayers == -1)
			{
				return;
			}
			if (this.FPSCamera == null)
			{
				return;
			}
			Physics.Raycast(this.FPSCamera.position, this.FPSCamera.forward, out this.raycastHit, this.camRaycastDistance, this.camRaycastLayers);
		}

		// Token: 0x06006E3E RID: 28222 RVA: 0x004429B8 File Offset: 0x00440BB8
		public void method_12()
		{
			if (this.characterCollider == null)
			{
				this.characterCollider = this.c;
			}
			if (this.characterCollider != null && this.characterCollider != this.c)
			{
				if (this.characterCollider.GetComponent<TriggerEventBroadcaster>() == null)
				{
					this.characterCollider.gameObject.AddComponent<TriggerEventBroadcaster>().target = base.gameObject;
				}
				if (this.lastCollider != null && this.lastCollider != this.c && this.lastCollider != this.characterCollider)
				{
					TriggerEventBroadcaster component = this.lastCollider.GetComponent<TriggerEventBroadcaster>();
					if (component != null)
					{
						UnityEngine.Object.Destroy(component);
					}
				}
			}
			this.lastCollider = this.characterCollider;
		}

		// Token: 0x06006E3F RID: 28223 RVA: 0x00442A8C File Offset: 0x00440C8C
		public void LateUpdate()
		{
			if (this.fullBody == null)
			{
				return;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				this.interactionEffectors[i].Update(base.transform, this.speed);
			}
			for (int j = 0; j < this.interactionEffectors.Length; j++)
			{
				this.interactionEffectors[j].ResetToDefaults(this.resetToDefaultsSpeed * this.speed);
			}
		}

		// Token: 0x06006E40 RID: 28224 RVA: 0x001C1717 File Offset: 0x001BF917
		public void method_13()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.fullBody == null)
			{
				return;
			}
			this.lookAt.SolveSpine();
		}

		// Token: 0x06006E41 RID: 28225 RVA: 0x00442B04 File Offset: 0x00440D04
		public void method_14()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.fullBody == null)
			{
				return;
			}
			for (int i = 0; i < this.interactionEffectors.Length; i++)
			{
				this.interactionEffectors[i].OnPostFBBIK();
			}
			this.lookAt.SolveHead();
		}

		// Token: 0x06006E42 RID: 28226 RVA: 0x00442B54 File Offset: 0x00440D54
		public void OnDestroy()
		{
			if (this.fullBody == null)
			{
				return;
			}
			IKSolverFullBodyBiped solver = this.fullBody.solver;
			solver.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Remove(solver.OnPreUpdate, new IKSolver.GDelegate47(this.method_13));
			IKSolverFullBodyBiped solver2 = this.fullBody.solver;
			solver2.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Remove(solver2.OnPostUpdate, new IKSolver.GDelegate47(this.method_14));
			this.OnInteractionStart = (InteractionSystem.GDelegate49)Delegate.Remove(this.OnInteractionStart, new InteractionSystem.GDelegate49(this.method_9));
			this.OnInteractionPause = (InteractionSystem.GDelegate49)Delegate.Remove(this.OnInteractionPause, new InteractionSystem.GDelegate49(this.method_6));
			this.OnInteractionResume = (InteractionSystem.GDelegate49)Delegate.Remove(this.OnInteractionResume, new InteractionSystem.GDelegate49(this.method_7));
			this.OnInteractionStop = (InteractionSystem.GDelegate49)Delegate.Remove(this.OnInteractionStop, new InteractionSystem.GDelegate49(this.method_8));
		}

		// Token: 0x06006E43 RID: 28227 RVA: 0x00442C50 File Offset: 0x00440E50
		public bool method_15(bool log)
		{
			if (this.fullBody == null)
			{
				if (log)
				{
					GClass1465.Log("FBBIK is null. Will not update the InteractionSystem", base.transform, false);
				}
				return false;
			}
			if (!this.initiated)
			{
				if (log)
				{
					GClass1465.Log("The InteractionSystem has not been initiated yet.", base.transform, false);
				}
				return false;
			}
			return true;
		}

		// Token: 0x06006E44 RID: 28228 RVA: 0x00442CA0 File Offset: 0x00440EA0
		public bool method_16(int index)
		{
			if (index < 0 || index >= this.triggersInRange.Count)
			{
				GClass1465.Log("Index out of range.", base.transform, false);
				return false;
			}
			if (this.triggersInRange[index] == null)
			{
				GClass1465.Log("The InteractionTrigger in the list 'inContact' has been destroyed", base.transform, false);
				return false;
			}
			return true;
		}

		// Token: 0x06006E45 RID: 28229 RVA: 0x001C173C File Offset: 0x001BF93C
		[ContextMenu("User Manual")]
		public void method_17()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page10.html");
		}

		// Token: 0x06006E46 RID: 28230 RVA: 0x001C1748 File Offset: 0x001BF948
		[ContextMenu("Scrpt Reference")]
		public void method_18()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_system.html");
		}

		// Token: 0x04006056 RID: 24662
		[Tooltip("If not empty, only the targets with the specified tag will be used by this Interaction System.")]
		public string targetTag = "";

		// Token: 0x04006057 RID: 24663
		[Tooltip("The fade in time of the interaction.")]
		public float fadeInTime = 0.3f;

		// Token: 0x04006058 RID: 24664
		[Tooltip("The master speed for all interactions.")]
		public float speed = 1f;

		// Token: 0x04006059 RID: 24665
		[Tooltip("If > 0, lerps all the FBBIK channels used by the Interaction System back to their default or initial values when not in interaction.")]
		public float resetToDefaultsSpeed = 1f;

		// Token: 0x0400605A RID: 24666
		[Header("Triggering")]
		[Tooltip("The collider that registers OnTriggerEnter and OnTriggerExit events with InteractionTriggers.")]
		[FormerlySerializedAs("collider")]
		public Collider characterCollider;

		// Token: 0x0400605B RID: 24667
		[Tooltip("Will be used by Interaction Triggers that need the camera's position. Assign the first person view character camera.")]
		[FormerlySerializedAs("camera")]
		public Transform FPSCamera;

		// Token: 0x0400605C RID: 24668
		[Tooltip("The layers that will be raycasted from the camera (along camera.forward). All InteractionTrigger look at target colliders should be included.")]
		public LayerMask camRaycastLayers;

		// Token: 0x0400605D RID: 24669
		[Tooltip("Max distance of raycasting from the camera.")]
		public float camRaycastDistance = 1f;

		// Token: 0x0400605F RID: 24671
		private List<InteractionTrigger> inContact = new List<InteractionTrigger>();

		// Token: 0x04006060 RID: 24672
		private List<int> bestRangeIndexes = new List<int>();

		// Token: 0x04006061 RID: 24673
		public InteractionSystem.GDelegate49 OnInteractionStart;

		// Token: 0x04006062 RID: 24674
		public InteractionSystem.GDelegate49 OnInteractionPause;

		// Token: 0x04006063 RID: 24675
		public InteractionSystem.GDelegate49 OnInteractionPickUp;

		// Token: 0x04006064 RID: 24676
		public InteractionSystem.GDelegate49 OnInteractionResume;

		// Token: 0x04006065 RID: 24677
		public InteractionSystem.GDelegate49 OnInteractionStop;

		// Token: 0x04006066 RID: 24678
		public InteractionSystem.GDelegate50 OnInteractionEvent;

		// Token: 0x04006067 RID: 24679
		public RaycastHit raycastHit;

		// Token: 0x04006068 RID: 24680
		[Space(10f)]
		[Tooltip("Reference to the FBBIK component.")]
		[SerializeField]
		private FullBodyBipedIK fullBody;

		// Token: 0x04006069 RID: 24681
		[Tooltip("Handles looking at the interactions.")]
		public InteractionLookAt lookAt = new InteractionLookAt();

		// Token: 0x0400606A RID: 24682
		private InteractionEffector[] interactionEffectors = new InteractionEffector[]
		{
			new InteractionEffector(FullBodyBipedEffector.Body),
			new InteractionEffector(FullBodyBipedEffector.LeftFoot),
			new InteractionEffector(FullBodyBipedEffector.LeftHand),
			new InteractionEffector(FullBodyBipedEffector.LeftShoulder),
			new InteractionEffector(FullBodyBipedEffector.LeftThigh),
			new InteractionEffector(FullBodyBipedEffector.RightFoot),
			new InteractionEffector(FullBodyBipedEffector.RightHand),
			new InteractionEffector(FullBodyBipedEffector.RightShoulder),
			new InteractionEffector(FullBodyBipedEffector.RightThigh)
		};

		// Token: 0x0400606B RID: 24683
		private bool initiated;

		// Token: 0x0400606C RID: 24684
		private Collider lastCollider;

		// Token: 0x0400606D RID: 24685
		private Collider c;

		// Token: 0x020027BA RID: 10170
		// (Invoke) Token: 0x06011D87 RID: 73095
		public delegate void GDelegate49(FullBodyBipedEffector effectorType, InteractionObject interactionObject);

		// Token: 0x020027BB RID: 10171
		// (Invoke) Token: 0x06011D8B RID: 73099
		public delegate void GDelegate50(FullBodyBipedEffector effectorType, InteractionObject interactionObject, InteractionObject.InteractionEvent interactionEvent);
	}
}
