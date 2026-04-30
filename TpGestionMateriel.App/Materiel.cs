abstract public class Materiel
{
    protected string reference;
    protected string marque;
    protected string modele;
    protected bool disponible;
    protected string etat;

    public Materiel(string reference, string marque, string modele, bool disponible, string etat)
    {
        this.reference = reference;
        this.marque = marque;
        this.modele = modele;
        this.disponible = disponible;
        this.etat = etat;
    }

    public string getReference() { return reference; }
    public string getMarque() { return marque; }
    public string getModele() { return modele; }
    public bool getDisponible() { return disponible; }
    public string getEtat() { return etat; }

    
    public void setReference(string reference) { this.reference = reference; }
    public void setMarque(string marque) { this.marque = marque; }
    public void setModele(string modele) { this.modele = modele; }
    public void setDisponible(bool disponible) { this.disponible = disponible; }
    public void setEtat(string etat) { this.etat = etat; }

    abstract public void CalculerDureeMaxEmprunt();

    public void AfficherInformation()
    {
        Console.WriteLine($"Ref : {reference} | Marque : {marque} | Modele : {modele} | Etat : {etat}");
    }
}