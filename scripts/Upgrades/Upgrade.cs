using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Godot;

/// <summary>
/// This class is used to upgrade all of a certain type of thing. Ex: All MachineGun bullet damage or all auto cannon fire rate
/// Constructor: (title, description, increaseAmount, towerVariable, fighterVariable)
/// </summary>

public class AllTypeUpgrade
{
    public string Title {get; set;}
    public string Description {get; set;}
    public float IncreaseAmount {get; set;} 
    public float TowerVar {get; set;}
    public float FighterVar {get; set;}

    void UpgradeMethod()
    {
        TowerVar += IncreaseAmount;
        FighterVar += IncreaseAmount;
    }

    public AllTypeUpgrade(string title, string description, float increaseAmount, float towerVar, float fighterVar)
    {
        Title = title;
        Description = description;
        IncreaseAmount = increaseAmount;
        TowerVar = towerVar;
        FighterVar = fighterVar;
    }
}

// This class is used to upgrade all of something for weapons on the tower
// Example would be: All tower weapon dmg increase
public class TowerDmgUpgrade
{
    string Title {get; set;}
    string Description {get; set;}
    float IncreaseAmount {get; set;} = 2;
    Turret turretType1 {get; set;}
    Turret turretType2 {get; set;}
    Turret turretType3 {get; set;}

    void UpgradeMethod()
    {
        List<Turret> turretList = new List<Turret>();

        foreach (Turret turret in turretList)
        {
            if (turret.GetType().ToString() == "AutoCannonTowerShip")
            {
                Global.Instance.BulDmgAutoTower += IncreaseAmount;
            }
            else if (turret.GetType().ToString() == "LaserCannon")
            {
                Global.Instance.BulDmgLaserTower += IncreaseAmount;
            }
            else if (turret.GetType().ToString() == "MachineGun")
            {
                Global.Instance.BulDmgMachineTower += IncreaseAmount;
            }
        }

    }

    public TowerDmgUpgrade(string title, string description, float increaseAmount, Turret turret1, Turret turret2, Turret turret3)
    {
        Title = title;
        Description = description;
        IncreaseAmount = increaseAmount;
        turretType1 = turret1;
        turretType2 = turret2;
        turretType2 = turret3;
    }
}