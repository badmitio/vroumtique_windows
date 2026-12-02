-- ====================================================================================
--  Procédures stockées, fonction stockée et triggers de l'application Windows
--
--  Les procédures sp_ecurie_lister / ajouter / modifier / supprimer et les deux
--  triggers sont identiques à ceux de la version web (v11) : les réimporter sur la
--  même base ne change rien pour le site.
--
--  À exécuter une fois sur la base utilisée par l'application, par exemple dans
--  phpMyAdmin : choisir la base, onglet "Importer", sélectionner ce fichier.
-- ====================================================================================

DELIMITER $$

-- Une écurie à partir de son identifiant (consultation paramétrée)
DROP PROCEDURE IF EXISTS sp_ecurie_trouver $$
CREATE PROCEDURE sp_ecurie_trouver(IN p_id INT)
BEGIN
    SELECT id, nom, logo
    FROM ecurie
    WHERE id = p_id;
END $$

-- ── PROCÉDURES D'ACTION ─────────────────────────────────────────────────────────────

-- Ajout d'une écurie


-- Suppression d'une écurie (la clé étrangère la refuse si des produits l'utilisent)

-- ── FONCTION STOCKÉE ────────────────────────────────────────────────────────────────

-- Total d'une commande (0 si elle n'a aucune ligne)
DROP FUNCTION IF EXISTS fn_commande_total $$
CREATE FUNCTION fn_commande_total(p_idCommande INT) RETURNS DECIMAL(10,2)
READS SQL DATA
BEGIN
    DECLARE v_total DECIMAL(10,2);

    SELECT COALESCE(SUM(p.prix * l.quantite), 0) INTO v_total
    FROM lignedecommande l
    INNER JOIN produit p ON p.id = l.idProduit
    WHERE l.idCommande = p_idCommande;

    RETURN v_total;
END $$



DELIMITER ;
