using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Repositories
{
    public class DemoRepository : IDemoRepository
    {
        private readonly IDemoService _demoService;
        public DemoRepository(IDemoService demoService)
        {
            _demoService = demoService;
        }
        public async Task<bool> ConfirmDemo(ConfirmDemo request)
        {
            try
            {
                var emailRecepients = new EmailRecipients()
                {
                    TeacherEmail = request.TeacherEmail,
                    StudentEmail = request.StudentEmail,
                };
                bool emailResponse = await _demoService.SendEmailAsync(emailRecepients);
                if (emailResponse)  
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex) {
                return false;
            }

            //logics
            //check if req is not null--> check if demo info is there if not send book demo mail but still save it to db later patch will be applied
            //add id to potential student and
            //retrevive the teacher info 
            //save data to potentialstudent table
            //if success send email to both student and teacher(in service class)
        }
    }
    public class EmailRecipients
    {
        public string TeacherEmail { get; set; }
        public string StudentEmail { get; set; }
    }

}
