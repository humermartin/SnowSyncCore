using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Linq;
using TamAccess.Base;

namespace TamAccess.Model
{
    public class TamEntityData
    {
        /// <summary>
        /// Retrieves tables and associated columns from EDM
        /// </summary>
        /// <param name="tam"></param>
        /// <returns></returns>
        public List<TamTable> GetTamSchemaEntities(Tam tam)
        {
            var metadata = ((IObjectContextAdapter)tam.Context).ObjectContext.MetadataWorkspace;
            var tables = metadata.GetItemCollection(DataSpace.SSpace)
                .GetItems<EntityContainer>()
                .Single()
                .BaseEntitySets
                .OfType<EntitySet>()
                .Where(s => !s.MetadataProperties.Contains("Type")
                            || s.MetadataProperties["Type"].ToString() == "Tables").OrderBy(o => o.Name).ToList();


            List<TamTable> tamTableList = new List<TamTable>();

            foreach (var table in tables)
            {
                TamTable tamTable = new TamTable();
                tamTable.Name = table.Name;

                var storageMetadata = metadata.GetItems(DataSpace.SSpace);
                var entityProps = (from s in storageMetadata where s.BuiltInTypeKind == BuiltInTypeKind.EntityType select s as EntityType);
                var entityStorageMetadata = (from m in entityProps where m.Name == table.Name select m).Single();

                //read navigation properties
                var entityType = table.GetType();
                var navProps = table.ElementType.NavigationProperties.Select(np => entityType.GetProperty(np.Name)).ToList();
                
                List<TamColumn> tamColumns = new List<TamColumn>();
                foreach (var item in entityStorageMetadata.Properties)
                {
                    TamColumn tamColumn = new TamColumn();
                    tamColumn.Name = item.Name;
                    tamColumn.DataType = item.TypeName;
                    tamColumn.MaxLength = item.MaxLength;

                    tamColumns.Add(tamColumn);
                }

                tamColumns.Insert(0, new TamColumn());
                tamTable.Columns = tamColumns;
                tamTableList.Add(tamTable);
            }
            
            return tamTableList;
        }

        private static string[] GetNaviProps(Type entityType)//eg typeof(Employee)
        {
            return entityType.GetProperties()
                .Where(p => (typeof(IEnumerable).IsAssignableFrom(p.PropertyType) && p.PropertyType != typeof(string)) || p.PropertyType.Namespace == entityType.Namespace)
                .Select(p => p.Name)
                .ToArray();
        }
    }
}
