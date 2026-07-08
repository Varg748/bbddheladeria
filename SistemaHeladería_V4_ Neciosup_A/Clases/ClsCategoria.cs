using SistemaHeladería_V4__Neciosup_A.DataClases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SistemaHeladería_V4__Neciosup_A.Classes
{
    public class ClsCategoria
    {
        // Usamos tu contexto real, tal como se ve en tu panel de propiedades
        DataClassesTablasDataContext dc = new DataClassesTablasDataContext();

        // ==========================================================
        // LISTAR TODO
        // ==========================================================
        public List<Categoria> Listar()
        {
            return dc.Categoria.ToList();
        }

        // ==========================================================
        // LISTAR 3 (Para el DataGridView con "Activo"/"Inactivo")
        // ==========================================================
        public void Listar3(DataGridView a)
        {
            var cat = (from c in dc.Categoria
                       select new
                       {
                           c.id_categ,
                           c.nombre,
                           c.descripcion,
                           Estado = c.estado.ToString() == "A" ? "Activo" : c.estado.ToString() == "I" ? "Inactivo" : "Desconocido"
                       }).ToList();

            a.DataSource = cat;
        }

        // ==========================================================
        // OBTENER UNA CATEGORÍA POR ID
        // ==========================================================
        public Categoria Obtener(int id)
        {
            return dc.Categoria.SingleOrDefault(c => c.id_categ == id);
        }

        // ==========================================================
        // AGREGAR
        // ==========================================================
        public void Agregar(Categoria objCat)
        {
            dc.Categoria.InsertOnSubmit(objCat);
            dc.SubmitChanges();
        }

        // ==========================================================
        // ACTUALIZAR
        // ==========================================================
        public void Actualizar(Categoria objCat)
        {
            var obj = dc.Categoria.SingleOrDefault(c => c.id_categ == objCat.id_categ);
            if (obj != null)
            {
                obj.nombre = objCat.nombre;
                obj.descripcion = objCat.descripcion;
                obj.estado = objCat.estado;

                dc.SubmitChanges();
            }
        }

        // ==========================================================
        // ELIMINAR
        // ==========================================================
        public void Eliminar(int id)
        {
            var obj = dc.Categoria.SingleOrDefault(c => c.id_categ == id);
            if (obj != null)
            {
                dc.Categoria.DeleteOnSubmit(obj);
                dc.SubmitChanges();
            }
        }

        // ==========================================================
        // BUSCAR (Filtra por nombre o descripción)
        // ==========================================================
        public void Buscar(DataGridView a, string valor)
        {
            // Usamos LINQ para buscar coincidencias (Contains actúa como el LIKE '%texto%' de SQL)
            var busqueda = (from c in dc.Categoria
                            where c.nombre.Contains(valor) || c.descripcion.Contains(valor)
                            select new
                            {
                                c.id_categ,
                                c.nombre,
                                c.descripcion,
                                Estado = c.estado.ToString() == "A" ? "Activo" : c.estado.ToString() == "I" ? "Inactivo" : "Desconocido"
                            }).ToList();

            a.DataSource = busqueda;
        }
    }
}