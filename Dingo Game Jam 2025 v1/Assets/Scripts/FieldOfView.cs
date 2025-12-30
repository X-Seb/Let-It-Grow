using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class FieldOfView : MonoBehaviour
{
	public float radius;
	[Range(0,360)]
	public float angle;

	public NavMeshAgent agent;
	private bool followsPlayer = true;
	private float cooldownTime = 10;
	private float timer = 0;
	public GameObject playerRef;
	public LayerMask targetMask;
	public LayerMask obstructionMask;

	public bool canSeePlayer;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(0.3f);
		playerRef = GameObject.FindGameObjectWithTag("PlayerObject");
		StartCoroutine(FOVRoutine());
	}

	private IEnumerator FOVRoutine()
	{
		WaitForSeconds wait = new WaitForSeconds(0.2f);

		while (true)
		{
			yield return wait;
			FieldOfViewCheck();
		}
	}

	private void FieldOfViewCheck()
	{
		Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, targetMask);

		if (rangeChecks.Length != 0)
		{
			Transform target = rangeChecks[0].transform;
			Vector3 directionToTarget = (target.position - transform.position).normalized;

			if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
			{
				float distanceToTarget = Vector3.Distance(transform.position, target.position);

				if (!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstructionMask))
				{
					canSeePlayer = true;
				}
				else
					canSeePlayer = false;
			}
			else
				canSeePlayer = false;
		}
		else if (canSeePlayer)
		{
			canSeePlayer = false;	
		}
	}

	private void Update()
	{
		if (canSeePlayer)
			followsPlayer = true;
		if (followsPlayer)
		{
			agent.SetDestination(playerRef.transform.position);
			if (timer > cooldownTime)
			{
				followsPlayer = false;
				timer = 0;
			}
			timer += Time.deltaTime;
		}
		else
		{
			agent.SetDestination(agent.transform.position);
		}

	}
}
