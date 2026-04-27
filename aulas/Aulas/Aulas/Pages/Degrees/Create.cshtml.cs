using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Aulas.Data;
using Aulas.Models;

namespace Aulas.Pages.Degrees
{
    public class CreateModel : PageModel{

        /// <summary>
        /// 
        /// </summary>
        private readonly Aulas.Data.ApplicationDbContext _context;

        /// <summary>
        /// this object represents of the web application 
        /// and it is used to acess information about the environment
        /// specifically to determine the path where the uploaded 
        /// iamge file should be 
        /// </summary>

        private readonly IWebHostEnvironment environment;

        public CreateModel(Aulas.Data.ApplicationDbContext context)
        {
            _context = context;
        }
        /// <summary>
        /// when the interaction 
        /// </summary>
        /// <returns></returns>
        public IActionResult OnGet()
        {
            return Page();
        }
        /// <summary>
        /// this property represent
        /// </summary>

        [BindProperty]
        public Degree Degree { get; set; } = default!;
        /// <summary>
        /// when the intruction between the user page is a POST 
        /// </summary>
        /// <returns></returns>

        // For more information, see https://aka.ms/RazorPagesCRUD.


        public async Task<IActionResult> OnPostAsync(){

            /*Algorithm to save the image file to the server 
             * and set the ImagetLogo property of the Degree object 
             * 
             * if we gave a file to upload 
             * if yes, we need to seee it it is an image 
             * if yes, we need to specify the image name
              define where to save the file
               assing the image name to the Degree object 
            save the file to the server 
            otherwise, 
            send an error message to the user 
            indicating that the file is not an image
             */
            //ensure that you have a file
            if (ImageLogo == null|| BadImageFormatException.Length == 0){
                ModelState.AddModelError("ImageLogo", "Please upload an image file")
                    return Page();



                //process of image file 
             string imgeName= Guid.NewGuid().ToString();+Path.


             Degree.Logotype = imageName;

                try{
                    _context.Degrees.Add(Degree);
                    await _context.SaveChangesAsync();
            //save the image file to the server 
            string imagePath= Path.Combine(imagePath, FileMode.Create)



                }


                if (!(ImageLogo.ContentType == "image/jpge")
                        return Page();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Degree.Add(Degree);
            await _context.SaveChangesAsync();
             

            return RedirectToPage("./Index");
        }
    }
}
