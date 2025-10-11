using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    [Header("Weapon Settings")]
    public Transform rightHandBone;  // Sağ el kemiği
    public Transform weaponSlot;     // Silah tutucu slot
    public GameObject currentWeapon; // Şu anki silah
    
    [Header("Weapon Positioning")]
    public Vector3 weaponPosition = new Vector3(0.1f, 0.05f, 0f);
    public Vector3 weaponRotation = new Vector3(0f, 90f, 0f);
    public Vector3 weaponScale = Vector3.one;
    
    [Header("Available Weapons")]
    public GameObject[] availableWeapons; // Mevcut silahlar
    public int currentWeaponIndex = 0;
    
    private void Start()
    {
        SetupWeaponSlot();
        EquipWeapon(currentWeaponIndex);
    }
    
    private void Update()
    {
        // Silah değiştirme (1, 2, 3 tuşları)
        if (Input.GetKeyDown(KeyCode.Alpha1))
            EquipWeapon(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            EquipWeapon(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            EquipWeapon(2);
    }
    
    private void SetupWeaponSlot()
    {
        // Sağ el kemiğini bul
        if (rightHandBone == null)
        {
            rightHandBone = FindBoneByName("mixamorig:RightHand");
            if (rightHandBone == null)
            {
                rightHandBone = FindBoneByName("RightHand");
            }
            if (rightHandBone == null)
            {
                rightHandBone = FindBoneByName("Hand_R");
            }
        }
        
        // Weapon slot oluştur
        if (weaponSlot == null && rightHandBone != null)
        {
            GameObject slotObject = new GameObject("WeaponSlot");
            weaponSlot = slotObject.transform;
            weaponSlot.SetParent(rightHandBone);
            weaponSlot.localPosition = weaponPosition;
            weaponSlot.localRotation = Quaternion.Euler(weaponRotation);
            weaponSlot.localScale = weaponScale;
        }
    }
    
    private Transform FindBoneByName(string boneName)
    {
        // Karakter altındaki tüm bone'ları ara
        Transform[] allChildren = GetComponentsInChildren<Transform>();
        foreach (Transform child in allChildren)
        {
            if (child.name.Contains(boneName))
            {
                Debug.Log($"Bone bulundu: {child.name}");
                return child;
            }
        }
        return null;
    }
    
    public void EquipWeapon(int weaponIndex)
    {
        if (availableWeapons == null || weaponIndex < 0 || weaponIndex >= availableWeapons.Length)
            return;
            
        // Mevcut silahı kaldır
        if (currentWeapon != null)
        {
            DestroyImmediate(currentWeapon);
        }
        
        // Yeni silahı yerleştir
        if (weaponSlot != null && availableWeapons[weaponIndex] != null)
        {
            currentWeapon = Instantiate(availableWeapons[weaponIndex], weaponSlot);
            currentWeapon.transform.localPosition = Vector3.zero;
            currentWeapon.transform.localRotation = Quaternion.identity;
            currentWeapon.transform.localScale = Vector3.one;
            
            currentWeaponIndex = weaponIndex;
            
            Debug.Log($"Silah değiştirildi: {availableWeapons[weaponIndex].name}");
        }
    }
    
    public GameObject GetCurrentWeapon()
    {
        return currentWeapon;
    }
    
    // Debug için bone hiyerarşisini yazdır
    [ContextMenu("List All Bones")]
    public void ListAllBones()
    {
        Transform[] allChildren = GetComponentsInChildren<Transform>();
        Debug.Log("=== BONE HİYERARŞİSİ ===");
        foreach (Transform child in allChildren)
        {
            if (child.name.ToLower().Contains("hand") || 
                child.name.ToLower().Contains("arm") ||
                child.name.Contains("mixamorig"))
            {
                Debug.Log($"Bone: {child.name} - Parent: {(child.parent ? child.parent.name : "None")}");
            }
        }
    }
}