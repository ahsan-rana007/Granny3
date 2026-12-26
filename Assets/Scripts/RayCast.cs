// dnSpy decompiler from Assembly-CSharp.dll class: RayCast
using System;
using UnityEngine;
using UnityEngine.UI;

public class RayCast : MonoBehaviour
{
	private void Start()
	{
		this.value = PlayerPrefs.GetInt("LevelNo");
		this.bedsound = false;
		this.Room1DoorCheck = false;
		this.Room2DoorCheck = false;
		this.Room3DoorCheck = false;
		this.Room4DoorCheck = false;
		this.Ward1DoorCheck = false;
		this.Ward2DoorCheck = false;
		this.Ward3DoorCheck = false;
		this.Ward4DoorCheck = false;
		this.Ward5DoorCheck = false;
		this.roomTable = false;
		this.Exit1DoorCheck = false;
	}

	private void Update()
	{
		this.rays = new Ray(base.gameObject.transform.position, base.transform.forward);
		if (Physics.Raycast(this.rays, out this.hit, this.range))
		{
			if (this.hit.transform.tag == "Room1" && !this.Room1DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Room2" && !this.Room2DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Room3" && !this.Room3DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Room4" && !this.Room4DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Ward1" && !this.Ward1DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Ward2" && !this.Ward2DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Ward3" && !this.Ward3DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Ward4" && !this.Ward4DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Ward5" && !this.Ward5DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Exit1" && !this.Exit1DoorCheck)
			{
				this.crossair.color = Color.red;
				this.Hand.SetActive(true);
			}
			if (this.hit.transform.tag == "Untagged")
			{
				this.crossair.color = Color.white;
				this.Hand.SetActive(false);
			}
			if (this.hit.transform.tag == "RoomThings" && !this.roomTable)
			{
				this.crossair.color = Color.red;
				this.RoomTable();
			}
			if (this.hit.transform.tag == "Complete")
			{
				this.Complete();
			}
			if (this.hit.transform.tag == "L1_Bed" && !this.bedsound)
			{
				this.crossair.color = Color.red;
				this.Bed();
				base.Invoke("L1_DoorOpen", 2f);
			}
			if (this.hit.transform.tag == "L2_Bed" && !this.bedsound)
			{
				this.crossair.color = Color.red;
				this.Bed();
				base.Invoke("L2_DoorOpen", 2f);
			}
			if (this.hit.transform.tag == "Bed" && !this.bedsound)
			{
				this.crossair.color = Color.red;
				this.Bed();
				if (this.value == 3)
				{
					this.Bed();
					base.Invoke("L3_Ward2", 2f);
				}
			}
			if (this.hit.transform.tag == "L4_Bed" && !this.bedsound)
			{
				this.crossair.color = Color.red;
				this.Bed();
				this.Level4();
			}
			if (this.hit.transform.tag == "Difficulty" && !this.bedsound)
			{
				this.crossair.color = Color.red;
				this.Bed();
				this.L4_GrannyCome();
			}
		}
	}

	public void HandClick()
	{
		if (this.hit.transform.tag == "Room1" && !this.Room1DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Room1();
		}
		if (this.hit.transform.tag == "Room2" && !this.Room2DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Room2();
		}
		if (this.hit.transform.tag == "Room3" && !this.Room3DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Room3();
		}
		if (this.hit.transform.tag == "Room4" && !this.Room4DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Room4();
		}
		if (this.hit.transform.tag == "Ward1" && !this.Ward1DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Ward1();
		}
		if (this.hit.transform.tag == "Ward2" && !this.Ward2DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Ward2();
		}
		if (this.hit.transform.tag == "Ward3" && !this.Ward3DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Ward3();
		}
		if (this.hit.transform.tag == "Ward4" && !this.Ward4DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Ward4();
		}
		if (this.hit.transform.tag == "Ward5" && !this.Ward5DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Ward5();
		}
		if (this.hit.transform.tag == "Exit1" && !this.Exit1DoorCheck)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Exit1();
		}
		if (this.hit.transform.tag == "RoomThings" && !this.roomTable)
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.RoomTable();
		}
		if (this.hit.transform.tag == "Bed")
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Bed();
		}
		if (this.hit.transform.tag == "L4_Bed")
		{
			this.Hand.SetActive(false);
			this.crossair.color = Color.white;
			this.Bed();
			this.Level4();
		}
	}

	private void Room1()
	{
		this.dooropen.Play();
		this.Room1Door[0].GetComponent<Animation>().Play("R1_Left");
		this.Room1Door[1].GetComponent<Animation>().Play("R1_Right");
		this.Room1DoorCheck = true;
	}

	private void Room2()
	{
		this.dooropen.Play();
		this.Room2Door[0].GetComponent<Animation>().Play("RightDoorAnim");
		this.Room2Door[1].GetComponent<Animation>().Play("LeftDoorAnim");
		this.Room2DoorCheck = true;
	}

	private void Room3()
	{
		this.dooropen.Play();
		this.Room3Door[0].GetComponent<Animation>().Play("R3_Left");
		this.Room3Door[1].GetComponent<Animation>().Play("R3_Right");
		this.Room3DoorCheck = true;
	}

	private void Room4()
	{
		this.dooropen.Play();
		this.Room4Door[0].GetComponent<Animation>().Play("R4_Left");
		this.Room4Door[1].GetComponent<Animation>().Play("R4_Right");
		this.Room4DoorCheck = true;
	}

	private void Ward1()
	{
		this.dooropen.Play();
		this.WardDoor1[0].GetComponent<Animation>().Play("Ward1_Right");
		this.WardDoor1[1].GetComponent<Animation>().Play("Ward1_Left");
		this.Ward1DoorCheck = true;
	}

	private void Ward2()
	{
		this.dooropen.Play();
		this.WardDoor2[0].GetComponent<Animation>().Play("Ward2_Left");
		this.WardDoor2[1].GetComponent<Animation>().Play("Ward2_Right");
		this.Ward2DoorCheck = true;
	}

	private void Ward3()
	{
		this.dooropen.Play();
		this.WardDoor3[0].GetComponent<Animation>().Play("Ward3_Left");
		this.WardDoor3[1].GetComponent<Animation>().Play("Ward3_Right");
		this.Ward3DoorCheck = true;
	}

	private void Ward4()
	{
		this.dooropen.Play();
		this.WardDoor4[0].GetComponent<Animation>().Play("Ward4_Right");
		this.WardDoor4[1].GetComponent<Animation>().Play("Ward4_Left");
		this.Ward4DoorCheck = true;
	}

	private void Ward5()
	{
		this.dooropen.Play();
		this.WardDoor5[0].GetComponent<Animation>().Play("Ward5_Left");
		this.WardDoor5[1].GetComponent<Animation>().Play("Ward5_Right");
		this.Ward5DoorCheck = true;
	}

	private void Exit1()
	{
		this.dooropen.Play();
		this.ExitDoor1[0].GetComponent<Animation>().Play("Exit1_Left");
		this.ExitDoor1[1].GetComponent<Animation>().Play("Exit1_Right");
		this.Exit1DoorCheck = true;
	}

	private void RoomTable()
	{
		this.TableFall.Play();
		this.roomtable.GetComponent<Animation>().Play("RoomThngs");
		base.Invoke("L1_DoorOpen", 2f);
		this.roomTable = true;
	}

	private void Level4()
	{
		this.Bedsound.Play();
		base.Invoke("L4_DoorOpen", 2f);
	}

	private void L4_DoorOpen()
	{
		if (!this.Room1DoorCheck)
		{
			this.dooropen.Play();
			this.Room1Door[0].GetComponent<Animation>().Play("R1_Left");
			this.Room1Door[1].GetComponent<Animation>().Play("R1_Right");
			base.Invoke("L4_GrannyCome", 1f);
			this.Room1DoorCheck = true;
		}
		base.Invoke("L4_GrannyCome", 1f);
		this.Room1DoorCheck = true;
	}

	private void L1_DoorOpen()
	{
		if (!this.Room2DoorCheck)
		{
			this.dooropen.Play();
			this.Room2Door[0].GetComponent<Animation>().Play("RightDoorAnim");
			this.Room2Door[1].GetComponent<Animation>().Play("LeftDoorAnim");
			base.Invoke("GrannyCome", 1f);
			this.Room2DoorCheck = true;
		}
		base.Invoke("GrannyCome", 1f);
		this.Room2DoorCheck = true;
	}

	private void L2_DoorOpen()
	{
		if (!this.Room4DoorCheck)
		{
			this.dooropen.Play();
			this.Room4Door[0].GetComponent<Animation>().Play("R4_Left");
			this.Room4Door[1].GetComponent<Animation>().Play("R4_Right");
			this.Room4DoorCheck = true;
			base.Invoke("L2_GrannyCome", 1f);
		}
		this.Room4DoorCheck = true;
		base.Invoke("L2_GrannyCome", 1f);
	}

	private void L3_Ward2()
	{
		if (!this.Ward2DoorCheck)
		{
			this.dooropen.Play();
			this.WardDoor2[0].GetComponent<Animation>().Play("Ward2_Left");
			this.WardDoor2[1].GetComponent<Animation>().Play("Ward2_Right");
			base.Invoke("L3_GrannyCome", 1f);
			this.Ward2DoorCheck = true;
		}
		base.Invoke("L3_GrannyCome", 1f);
		this.Ward2DoorCheck = true;
	}

	private void GrannyCome()
	{
		this.L1_RoomGranny.SetActive(true);
		this.LobbyGranny.SetActive(false);
	}

	private void L2_GrannyCome()
	{
		this.L2_RoomGranny.SetActive(true);
		this.LobbyGranny.SetActive(false);
	}

	private void L3_GrannyCome()
	{
		this.L3_RoomGranny.SetActive(true);
		this.LobbyGranny.SetActive(false);
		base.Invoke("NotFound", 20f);
	}

	private void L4_GrannyCome()
	{
		this.L4_RoomGranny.SetActive(true);
		this.LobbyGranny.SetActive(false);
	}

	private void NotFound()
	{
		this.L3_RoomGranny.SetActive(false);
		this.LobbyGranny.SetActive(true);
	}

	private void Bed()
	{
		if (!this.bedsound)
		{
			this.Bedsound.Play();
			this.bedsound = true;
		}
	}

	private void Complete()
	{
		GameManager.instance.onComplete();
	}

	public Image crossair;

	private Ray rays;

	public GameObject[] Room1Door;

	public GameObject[] Room2Door;

	public GameObject[] Room3Door;

	public GameObject[] Room4Door;

	public GameObject[] WardDoor1;

	public GameObject[] WardDoor2;

	public GameObject[] WardDoor3;

	public GameObject[] WardDoor4;

	public GameObject[] WardDoor5;

	public GameObject[] ExitDoor1;

	public GameObject roomtable;

	private bool Room1DoorCheck;

	private bool Room2DoorCheck;

	private bool Room3DoorCheck;

	private bool Room4DoorCheck;

	private bool Ward1DoorCheck;

	private bool Ward2DoorCheck;

	private bool Ward3DoorCheck;

	private bool Ward4DoorCheck;

	private bool Ward5DoorCheck;

	private bool bedsound;

	private bool roomTable;

	private bool Exit1DoorCheck;

	public GameObject L1_RoomGranny;

	public GameObject L2_RoomGranny;

	public GameObject L3_RoomGranny;

	public GameObject L4_RoomGranny;

	public GameObject LobbyGranny;

	public AudioSource dooropen;

	public AudioSource TableFall;

	public AudioSource Bedsound;

	private float range = 1f;

	private RaycastHit hit;

	public GameObject Hand;

	private int value;
}
