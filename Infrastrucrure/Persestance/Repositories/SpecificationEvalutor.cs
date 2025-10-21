using Domain.Contracts;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Repositories
{
    internal static class SpecificationEvalutor
    {
        public static IQueryable<T> GetQuery<T>
            (
            IQueryable<T> inputQuery,
            Specifications<T> specifications
            ) where T : class
             {
            //step01:Get the Dbset
            var query = inputQuery;
            //step02:Critera
            if (specifications.Critera is not null)
                query = query.Where(specifications.Critera);
            ////step: Includes
            //foreach (var item in specifications.IncludeExperssion) 
            //{
            //    query = query.Include(item);
            //}
            query = specifications.IncludeExperssion.Aggregate(query, (currentQuery, includeExpression) => currentQuery.Include(includeExpression));

            #region For Sorting
            if (specifications.OrderBy is not null)
            {
                query = query.OrderBy(specifications.OrderBy);
            } else if(specifications.OrderByDescending is not null )
            {
                query=query.OrderByDescending(specifications.OrderByDescending);
            }

            if (specifications.IsPaginated)
            {
                query = query.Skip(specifications.skip).Take(specifications.take);
                
            }

            #endregion

            return query;







             }
    }
}
