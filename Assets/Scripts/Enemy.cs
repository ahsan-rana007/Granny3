// dnSpy decompiler from Assembly-CSharp.dll class: Enemy
using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
	private void Start()
	{
		this.anim = base.GetComponent<Animator>();
	}

	private void Update()
	{
		Vector3 vector = this.player.position - base.transform.position;
		vector.y = 0f;
		float num = Vector3.Angle(vector, this.head.up);
		if (this.waypoint.Length > 0)
		{
			this.anim.SetBool("isIdle", false);
			this.anim.SetBool("isWalking", true);
			if (Vector3.Distance(this.waypoint[this.currentwp].transform.position, base.transform.position) < this.accuracywp)
			{
				this.currentwp++;
				if (this.currentwp >= this.waypoint.Length)
				{
					this.currentwp = 0;
				}
			}
			vector = this.waypoint[this.currentwp].transform.position - base.transform.position;
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(vector), this.rotspeed * Time.deltaTime);
			base.transform.Translate(0f, 0f, Time.deltaTime * this.speed);
		}
		if (Vector3.Distance(this.player.position, base.transform.position) < 5f && (num < 360f || this.state == "pursuing"))
		{
			this.state = "pursuing";
			Vector3 forward = this.player.position - base.transform.position;
			forward.y = 0f;
			base.gameObject.GetComponent<AudioSource>().PlayOneShot(this.Enemysound);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(forward), 1f);
			if (forward.magnitude > 1.5f)
			{
				base.transform.Translate(0f, 0f, 0.03f);
				this.anim.SetBool("isWalking", true);
				this.anim.SetBool("isAttacking", false);
			}
			else
			{
				this.anim.SetBool("isAttacking", true);
				this.anim.SetBool("isWalking", false);
				base.Invoke("bloodimgs", 1f);
				base.Invoke("Fail", 1.5f);
			}
		}
		else
		{
			this.anim.SetBool("isWalking", true);
			this.anim.SetBool("isAttacking", false);
			this.state = "petrol";
		}
	}

	private void Fail()
	{
		GameManager.instance.LevelFail();
	}

	private void bloodimgs()
	{
		this.soundenemy.PlayOneShot(this.hitSound);
		this.bloodimg.SetActive(true);
	}

	public Transform player;

	public Transform head;

	private Animator anim;

	public AudioClip hitSound;

	public AudioClip Enemysound;

	public AudioSource soundenemy;

	public GameObject bloodimg;

	public string state = "petrol";

	public GameObject[] waypoint;

	private int currentwp;

	public float rotspeed = 0.2f;

	public float speed = 1.5f;

	private float accuracywp = 5f;

	public bool var;
}
