public class gestionMateriel
{
    private List<Materiel> materiels;

    public void setMateriels(List<Materiel> materiels)
    {
        this.materiels = materiels;
    }

    public gestionMateriel()
    {
        this.materiels = new List<Materiel>();
    }

    public bool AjouterMateriel(Materiel materiel)
    {
        try
        {
            materiels.Add(materiel);
        } catch
        {
            Console.WriteLine("Erreur");
        }
        
        return true;
    }

    public void RechercherParReference(string reference)
    {
        foreach (Materiel m in materiels)
        {
            if (m.getReference() == reference)
            {
                m.AfficherInformation();
            }
        }
    }

    public void EmprunterMateriel()
    {
        
    }


}