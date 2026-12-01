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

-- ── PROCÉDURES DE CONSULTATION ──────────────────────────────────────────────────────

-- Liste de toutes les écuries
DROP PROCEDURE IF EXISTS sp_ecurie_lister $$
CREATE PROCEDURE sp_ecurie_lister()
BEGIN
    SELECT id, nom, logo
    FROM ecurie
    ORDER BY id;
END $$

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
DROP PROCEDURE IF EXISTS sp_ecurie_ajouter $$
CREATE PROCEDURE sp_ecurie_ajouter(IN p_nom VARCHAR(100) CHARACTER SET utf8mb4,
                                   IN p_logo VARCHAR(255) CHARACTER SET utf8mb4)
BEGIN
    INSERT INTO ecurie (nom, logo)
    VALUES (p_nom, p_logo);
END $$

-- Modification d'une écurie
DROP PROCEDURE IF EXISTS sp_ecurie_modifier $$
CREATE PROCEDURE sp_ecurie_modifier(IN p_id INT,
                                    IN p_nom VARCHAR(100) CHARACTER SET utf8mb4,
                                    IN p_logo VARCHAR(255) CHARACTER SET utf8mb4)
BEGIN
    UPDATE ecurie
    SET nom = p_nom, logo = p_logo
    WHERE id = p_id;
END $$

-- Suppression d'une écurie (la clé étrangère la refuse si des produits l'utilisent)
DROP PROCEDURE IF EXISTS sp_ecurie_supprimer $$
CREATE PROCEDURE sp_ecurie_supprimer(IN p_id INT)
BEGIN
    DELETE FROM ecurie
    WHERE id = p_id;
END $$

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

-- ── TRIGGERS ────────────────────────────────────────────────────────────────────────
-- La base refuse elle-même une ligne de commande dont la quantité est absente ou
-- inférieure à 1. Ils se déclenchent automatiquement : aucun appel dans le C#.

DROP TRIGGER IF EXISTS trg_lignedecommande_avant_ajout $$
CREATE TRIGGER trg_lignedecommande_avant_ajout
BEFORE INSERT ON lignedecommande
FOR EACH ROW
BEGIN
    IF NEW.quantite IS NULL OR NEW.quantite < 1 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Ajout refuse : la quantite doit etre superieure ou egale a 1';
    END IF;
END $$

DROP TRIGGER IF EXISTS trg_lignedecommande_avant_modif $$
CREATE TRIGGER trg_lignedecommande_avant_modif
BEFORE UPDATE ON lignedecommande
FOR EACH ROW
BEGIN
    IF NEW.quantite IS NULL OR NEW.quantite < 1 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Modification refusee : la quantite doit etre superieure ou egale a 1';
    END IF;
END $$

DELIMITER ;
