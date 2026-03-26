using Godot;
#region Interface
public interface Upgrade
{
    public int Level {get; set;}
    public string Title {get; set;} // no more than 20 char
    public string Description {get; set;} // no more than 30 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "";
        }
        else if (Level == 2)
        {
            Description = "";
        }        
        else if (Level == 3)
        {
            Description = "";
        }        
        else if (Level == 4)
        {
            Description = "";
        }        
        else if (Level == 5)
        {
            Description = "";
        }
        else if (Level == 6)
        {
            Description = "";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            
        }
        else if (Level == 2)
        {
            
        }        
        else if (Level == 3)
        {
            
        }        
        else if (Level == 4)
        {
            
        }        
        else if (Level == 5)
        {
            
        }
        else if (Level == 6)
        {
            
        }

        // Here is where we will do the thing
    }

}
#endregion
/**************************** Upgrade Classes ********************************/

#region MachineF
/**************************** Machine Gun Fighter ****************************/
public class MachineFighterUpgrade : Upgrade
{
    public int Level {get; set;} = 0;
    public string Title {get; set;} = "Fighter Machine Gun"; // no more than 20 char
    public string Description {get; set;} = "High Fire Rate, Low Damage"; // no more than 20 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 2)
        {
            Description = "+1 Projectile";
        }        
        else if (Level == 3)
        {
            Description = "Fire Rate Increase";
        }        
        else if (Level == 4)
        {
            Description = "20% Damage increase";
        }        
        else if (Level == 5)
        {
            Description = "Bullets Explode on Impact";
        }
        else if (Level == 6)
        {
            Description = "20% Explosion Radius Increase";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            // 20% damage increase
            Global.Instance.BulDmgMachineFighter = (Global.Instance.BulDmgMachineFighter * 0.2f )+ Global.Instance.BulDmgMachineFighter;
        }
        else if (Level == 2)
        {
            // This one makes it so the MG shoots an additional projectile
            Global.Instance.MachineFighterUpgrade = true;
        }        
        else if (Level == 3)
        {
            // Fire Rate increase
            Global.Instance.FireRateMachineFighter = 0.1f;
        }        
        else if (Level == 4)
        {
            // Damage increase
            Global.Instance.BulDmgMachineFighter = (Global.Instance.BulDmgMachineFighter * 0.2f )+ Global.Instance.BulDmgMachineFighter;
        }        
        else if (Level == 5)
        {
            // Bullet explosion functionality
            Global.Instance.MachineFighterBulletExplosion = true;
        }
        else if (Level == 6)
        {
            // Explosion radius increased
            Global.Instance.MachineFighterBulletExplosionRadiusIncrease = true;
        }

        // Here is where we will do the thing
    }
}
#endregion
#region MachineT
/**************************** Machine Gun Tower ****************************/
public class MachineTowerUpgrade : Upgrade
{
    public int Level {get; set;} = 0;
    public string Title {get; set;} = "Frigate Machine Gun"; // no more than 15 char
    public string Description {get; set;} = "High Fire Rate, Low Damage"; // no more than 20 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 2)
        {
            Description = "+1 Projectile";
        }        
        else if (Level == 3)
        {
            Description = "Fire Rate Increase";
        }        
        else if (Level == 4)
        {
            Description = "20% Damage increase";
        }        
        else if (Level == 5)
        {
            Description = "Bullets Explode on Impact";
        }
        else if (Level == 6)
        {
            Description = "20% Explosion Radius Increase";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            // 20% damage increase
            Global.Instance.BulDmgMachineTower = (Global.Instance.BulDmgMachineTower * 0.2f )+ Global.Instance.BulDmgMachineTower;
        }
        else if (Level == 2)
        {
            // This one makes it so the MG shoots an additional projectile
            Global.Instance.MachineTowerUpgrade = true;
        }        
        else if (Level == 3)
        {
            // FireRateIncrease
            Global.Instance.FireRateMachineTower = 0.1f;
        }        
        else if (Level == 4)
        {
            // Damage increase
            Global.Instance.BulDmgMachineTower = (Global.Instance.BulDmgMachineTower * 0.2f )+ Global.Instance.BulDmgMachineTower;
        }        
        else if (Level == 5)
        {
            // Bullet explosion functionality
            Global.Instance.MachineTowerBulletExplosion = true;
        }
        else if (Level == 6)
        {
            // Explosion radius increased
            Global.Instance.MachineTowerBulletExplosionRadiusIncrease = true;
        }

        // Here is where we will do the thing
    }
}
#endregion
#region AutoFighter

public class AutoFighterUpgrade : Upgrade
{
    public int Level {get; set;}
    public string Title {get; set;} = "Fighter Auto Cannon";// no more than 20 char
    public string Description {get; set;} = "Low Fire Rate, High Damage"; // no more than 30 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 2)
        {
            Description = "20% Fire Rate increase";
        }        
        else if (Level == 3)
        {
            Description = "Bullets Explode on Impact";
        }        
        else if (Level == 4)
        {
            Description = "20% Damage increase";
        }        
        else if (Level == 5)
        {
            Description = "20% Explosion Radius Increase";
        }
        else if (Level == 6)
        {
            Description = "Burst Fire";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            // 20% damage increase
            Global.Instance.BulDmgAutoFighter = Global.Instance.BulDmgAutoFighter * 1.2f;
        }
        else if (Level == 2)
        {
            // 20% fire rate increase
            Global.Instance.FireRateAutoFighter = Global.Instance.FireRateAutoFighter - Global.Instance.FireRateAutoFighter*0.2f;
        }        
        else if (Level == 3)
        {
            // bullets explode on impact
            Global.Instance.AutoFighterBulletExplosion = true;
        }        
        else if (Level == 4)
        {
            // damage increase by 20%
            Global.Instance.BulDmgAutoFighter = Global.Instance.BulDmgAutoFighter * 1.2f;
        }        
        else if (Level == 5)
        {
            // bullet explosion radius increased by 20%
            Global.Instance.AutoFighterBulletExplosionRadiusIncrease = true;
        }
        else if (Level == 6)
        {
            Global.Instance.AutoFighterBurstFire = true;
            // burst fire
        }

        // Here is where we will do the thing
    }
}

#endregion
#region AutoTower
public class AutoTowerUpgrade : Upgrade
{
    public int Level {get; set;}
    public string Title {get; set;} = "Frigate Auto Cannon";// no more than 20 char
    public string Description {get; set;} = "Low Fire Rate, High Damage"; // no more than 30 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 2)
        {
            Description = "20% Fire Rate increase";
        }        
        else if (Level == 3)
        {
            Description = "Bullets Explode on Impact";
        }        
        else if (Level == 4)
        {
            Description = "20% Damage increase";
        }        
        else if (Level == 5)
        {
            Description = "20% Explosion Radius Increase";
        }
        else if (Level == 6)
        {
            Description = "Burst Fire";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            // 20% damage increase
            Global.Instance.BulDmgAutoTower = Global.Instance.BulDmgAutoTower * 1.2f;
        }
        else if (Level == 2)
        {
            // 20% fire rate increase
            Global.Instance.FireRateAutoTower = Global.Instance.FireRateAutoTower - Global.Instance.FireRateAutoTower*0.2f;
        }        
        else if (Level == 3)
        {
            // bullets explode on impact
            Global.Instance.AutoTowerBulletExplosion = true;
        }        
        else if (Level == 4)
        {
            // damage increase by 20%
            Global.Instance.BulDmgAutoTower = Global.Instance.BulDmgAutoTower * 1.2f;
        }        
        else if (Level == 5)
        {
            // bullet explosion radius increased by 20%
            Global.Instance.AutoTowerBulletExplosionRadiusIncrease = true;
        }
        else if (Level == 6)
        {
            Global.Instance.AutoTowerBurstFire = true;
            // burst fire
        }

        // Here is where we will do the thing
    }
}

#endregion
#region LaserFighter
public class LaserFighterUpgrade : Upgrade
{
    public int Level {get; set;} = 0;
    public string Title {get; set;} = "Fighter Laser Beam"; // no more than 20 char
    public string Description {get; set;} = "Beam weapon, hurts first enemy"; // no more than 30 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 2)
        {
            Description = "Beam width doubled";
        }        
        else if (Level == 3)
        {
            Description = "20% Fire Rate increase";
        }        
        else if (Level == 4)
        {
            Description = "Beam width doubled";
        }        
        else if (Level == 5)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 6)
        {
            Description = "Double Fire Rate";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            // 20% damage increase
            Global.Instance.BulDmgLaserFighter = Global.Instance.BulDmgLaserFighter*1.2f;
        }
        else if (Level == 2)
        {
            // beam size increase
            Global.Instance.LaserFighterSizeUp1 = true;
        }        
        else if (Level == 3)
        {
            // Fire rate increase
            Global.Instance.FireRateLaserFighter = Global.Instance.FireRateLaserFighter*0.8f;
        }        
        else if (Level == 4)
        {
            // beam size increase 2
            Global.Instance.LaserFighterSizeUp2 = true;
        }        
        else if (Level == 5)
        {
            // damage increase
            Global.Instance.BulDmgLaserFighter = Global.Instance.BulDmgLaserFighter*1.2f;
        }
        else if (Level == 6)
        {
            // Fire Rate Increase
            Global.Instance.FireRateLaserFighter = Global.Instance.FireRateLaserFighter/2f;
        }

        // Here is where we will do the thing
    }
}


#endregion

#region LaserTower
public class LaserTowerUpgrade : Upgrade
{
    public int Level {get; set;} = 0;
    public string Title {get; set;} = "Tower Laser Beam"; // no more than 20 char
    public string Description {get; set;} = "Beam weapon, hurts first enemy"; // no more than 30 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 2)
        {
            Description = "Beam width doubled";
        }        
        else if (Level == 3)
        {
            Description = "20% Fire Rate increase";
        }        
        else if (Level == 4)
        {
            Description = "Beam width doubled";
        }        
        else if (Level == 5)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 6)
        {
            Description = "Double Fire Rate";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            // 20% damage increase
            Global.Instance.BulDmgLaserTower = Global.Instance.BulDmgLaserTower*1.2f;
        }
        else if (Level == 2)
        {
            // beam size increase
            Global.Instance.LaserTowerSizeUp1 = true;
        }        
        else if (Level == 3)
        {
            // Fire rate increase
            Global.Instance.FireRateLaserTower = Global.Instance.FireRateLaserTower*0.8f;
        }        
        else if (Level == 4)
        {
            // beam size increase 2
            Global.Instance.LaserTowerSizeUp2 = true;
        }        
        else if (Level == 5)
        {
            // damage increase
            Global.Instance.BulDmgLaserTower = Global.Instance.BulDmgLaserTower*1.2f;
        }
        else if (Level == 6)
        {
            // Fire Rate Increase
            Global.Instance.FireRateLaserTower = Global.Instance.FireRateLaserTower/2f;
        }

        // Here is where we will do the thing
    }
}
#endregion

#region DashUpgrade

public class DashUpgrade : Upgrade
{
    public int Level {get; set;} = 1;
    public string Title {get; set;} = "Fighter Dash";// no more than 20 char
    public string Description {get; set;} = "Fighter can dash, deals damage"; // no more than 30 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 2)
        {
            Description = "Cooldown reduced";
        }        
        else if (Level == 3)
        {
            Description = "Distance Increase";
        }        
        else if (Level == 4)
        {
            Description = "Cooldown reduced";
        }        
        else if (Level == 5)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 6)
        {
            Description = "+1 Dash Count";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            // Damage increase
            Global.Instance.DashDamage = Global.Instance.DashDamage*1.2f;
        }
        else if (Level == 2)
        {
            // Cooldown reduced
            Global.Instance.DashCooldown = Global.Instance.DashCooldown*0.8f;
        }        
        else if (Level == 3)
        {
            // Distance Increase
            Global.Instance.DashDistanceTime = Global.Instance.DashDistanceTime*1.2f;
        }        
        else if (Level == 4)
        {
            // Cooldown reduced
            Global.Instance.DashCooldown = Global.Instance.DashCooldown*0.8f;

        }        
        else if (Level == 5)
        {
            // Damage increase
            Global.Instance.DashDamage = Global.Instance.DashDamage*1.2f;

        }
        else if (Level == 6)
        {
            // +1 Dash
            Global.Instance.DashExtra = true;
        }

        // Here is where we will do the thing
    }

}

// Health increase needs tower ship health global var
public class HealthIncrease : Upgrade
{
    public int Level {get; set;}
    public string Title {get; set;} = "Health Increase";// no more than 20 char
    public string Description {get; set;} = "Heals 20% colony ship health"; // no more than 30 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        Description = "Heals 20% colony ship health";
    }
    public void ApplyUpgrade()
    {
        //Global.Instance.TowerShipHealth += TowerShipHealthMax*0.2f;
    }

}

#endregion