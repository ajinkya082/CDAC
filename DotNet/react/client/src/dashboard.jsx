import axios from "axios";
import { useEffect, useState } from "react";
import '../node_modules/bootstrap/dist/css/bootstrap.css'

function dashboard() {
    const [emps, SetEmps] = useState([]);
    const [emp, setEmp] = useState({ Id: 0, Name: '', Address: '' });

    //Api of Backend Application
    var url = `https://localhost:44372/api/Emps`;

    const getEmps = () => {
        axios.get(url).then((result) => {
            SetEmps(result.data);
        });
    };

    useEffect(() => {
        getEmps();
    }, []);

    const OnTextChange=(args)=>{
        const copyOfEmp={...emp};
        copyOfEmp[args.target.name]=args.target.value;
        setEmp(copyOfEmp);
    };

    const AddRecord=()=>{
        axios.post(url,emp).then((result)=>{
            if(result.status==201){
                setEmp({Id:0, Name: '', Address: ''});
                getEmps();
            }
        });
    }

    const UpdateRecord=()=>{
        axios.put(url+"/"+emp.Id,emp).then((result)=>{
            if(result.status==204){
                setEmp({Id:0, Name: '', Address: ''});
                getEmps();
            }
        })
    }

    const RemoveRecord=(id)=>{
        axios.delete(url+"/"+id).then((result)=>{
            if(result.status==204){
                getEmps();
            }
        });
    };

    return (
        <div>
            <h1>Dashboard</h1>
            <hr />
            <div className="container table-responsive">
                <table className="table table-bordered">
                    <tbody>
                        <tr>
                            <td>Name:</td>
                            <td><input type="text" name="Name" value={emp.Name} onChange={OnTextChange}/></td>
                        </tr>
                        <tr>
                            <td>Address:</td>
                            <td><input type="text" name="Address" value={emp.Address} onChange={OnTextChange}/></td>
                        </tr>
                        <tr>
                            <td colSpan={2}>
                                <button className="btn btn-primary" onClick={AddRecord}>Add Record</button> {'    '}<button className="btn btn-secondary" onClick={UpdateRecord}>Update Record</button> 
                                
                            </td>
                        </tr>
                    </tbody>

                </table>
            </div>
            <hr />
            <div className="container table-responsive">
                <div className="row">
                    <table className="table table-bordered">
                        <thead>
                            <tr>
                                <th>Id</th>
                                <th>Name</th>
                                <th>Address</th>
                            </tr>
                        </thead>
                        <tbody>
                            {
                                emps.map((e)=>{
                                    return(
                                        <tr key={e.Id}>
                                            <td>{e.Id}</td>
                                            <td>{e.Name}</td>
                                            <td>{e.Address}</td>
                                            <td>
                                                <button onClick={()=>{setEmp(e);}} className="btn btn-warning">Edit</button>
                                            </td>
                                            <td>
                                                <button onClick={()=>{RemoveRecord(e.Id);}} className="btn btn-danger">Delete</button>
                                            </td>
                                        </tr>
                                    )
                                })
                            }
                        </tbody>
                    </table>
                </div>

            </div>
        </div>
    );
}

export default dashboard
