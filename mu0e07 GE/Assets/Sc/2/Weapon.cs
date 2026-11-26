using UnityEngine;

public class Weapon
{
    public string name;
    public int durability;

    public Weapon(string name, int durability)
    {
        this.name = name;
        this.durability = durability;
    }
    public bool Use()
    {
        if (durability <= 0) return false;
        durability--;
        return true;
    }

    [ContextMenu("클래스 실습")]
    void ShowWeapon()
    {
        Weapon sword = new Weapon("낡은 검", 2);
        for (int i = 0; i < 3; i++)
        {
            if (sword.Use())
            {
                Debug.Log(sword.name + " 사용, 남은 내구도 " + sword.durability);
            }
            else
            {
                Debug.Log(sword.name + " 부서짐");
            }
        }
    }
}
