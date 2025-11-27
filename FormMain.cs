//using System.Xml;
using Microsoft.VisualBasic;
using System.CodeDom;
using System.Xml;

namespace XmlManager
{
    public partial class FormMain : Form
    {
        string _xmlDirectory;
        string _xmlFilename;
        string _xmlFullPath;

        System.Xml.XmlDocument _xmlDocument;

        string _profileNameNew;
        //string _profileNameCurrent;
        //int _profileIndexCurrent;

        public FormMain()
        {
            InitializeComponent();
        }

        private void initValues()
        {
            _xmlDirectory = System.IO.Directory.GetCurrentDirectory();
            _xmlFilename = String.Concat(System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, ".xml");
            _xmlFullPath = System.IO.Path.Combine(_xmlDirectory, _xmlFilename);

            _xmlDocument = new System.Xml.XmlDocument();

            _profileNameNew = "";
            //_profileNameCurrent = "";
            //_profileIndexCurrent = 0;

            //
            txtXmlFileFullPath.Text = _xmlFullPath;

            stripStatusMain.Text = "";

        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            initValues();

            xmlFileCreate();

            _xmlDocument.Load(_xmlFullPath);

            profilesLoadList();

            if (cboProfiles.Items.Count > 0) 
            { 
                profilesLoadValues();
            }
        }

        private void xmlFileCreate()
        {
            if (File.Exists(_xmlFullPath))
            {

                return;
            }
            else
            {
                System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
                settings.Indent = true; // For readable, indented XML
                settings.IndentChars = "  "; // Use two spaces for indentation

                using (System.Xml.XmlWriter xmlWriter = System.Xml.XmlWriter.Create(_xmlFullPath, settings))
                {
                    xmlWriter.WriteStartDocument(); // Writes the XML declaration (e.g., <?xml version="1.0" encoding="utf-8"?>)
                    xmlWriter.WriteStartElement("Profiles"); // Root element

                    xmlWriter.WriteEndElement(); // End of RootElement
                    xmlWriter.WriteEndDocument(); // Closes the document

                    stripStatusMain.Text = String.Concat("XML file created successfully: ", _xmlFullPath);
                }
            }


        }


        private void profilesLoadList()
        {
            cboProfiles.Items.Clear();

            System.Xml.XmlNode xmlNodeRoot = _xmlDocument.DocumentElement; // Gets the root element of the document

            if (xmlNodeRoot != null && xmlNodeRoot.HasChildNodes)
            {
                foreach (XmlNode childNode in xmlNodeRoot.ChildNodes)
                {
                    // You can check the node type if needed (e.g., Element, Text)
                    if (childNode.NodeType == XmlNodeType.Element)
                    {
                        // Access properties of the child node
                        string nodeName = childNode.Name;

                        cboProfiles.Items.Add(nodeName);

                    }
                }
            }
            cboProfiles.SelectedIndex = (cboProfiles.Items.Count == 0) ? -1 : 0;

        }

        private void profilesLoadValues()
        {
            string profileName = cboProfiles.Text;

            System.Xml.XmlNode nodeItem01 = _xmlDocument.SelectSingleNode(String.Concat("//", profileName, "/Item01"));
            txtItem01.Text = nodeItem01.InnerText;

            System.Xml.XmlNode nodeItem02 = _xmlDocument.SelectSingleNode(String.Concat("//", profileName, "/Item02"));
            txtItem02.Text = nodeItem02.InnerText;

            System.Xml.XmlNode nodeItem03 = _xmlDocument.SelectSingleNode(String.Concat("//", profileName, "/Item03"));
            txtItem03.Text = nodeItem03.InnerText;
            //System.Xml.XmlNode xmlNodeRoot = _xmlDocument.DocumentElement; // Gets the root element of the document

            //if (xmlNodeRoot != null && xmlNodeRoot.HasChildNodes)
            //{
            //    foreach (XmlNode childNode in xmlNodeRoot.ChildNodes)
            //    {
            //        // You can check the node type if needed (e.g., Element, Text)
            //        if (childNode.NodeType == XmlNodeType.Element)
            //        {
            //            // Access properties of the child node
            //            string nodeName = childNode.Name;

            //            cboProfiles.Items.Add(nodeName);


            //            // Display or process the information in your WinForms UI
            //            //MessageBox.Show($"Child Node Name: {nodeName}, Value: {nodeValue}");

            //            //// If the child node itself has children, you can recursively process them
            //            //if (childNode.HasChildNodes)
            //            //{
            //            //    // Call a recursive function or another loop here
            //            //    // Example: ProcessGrandChildren(childNode);
            //            //}
            //        }
            //    }
            //}


            //_profileIndexCurrent = cboProfiles.Items.Count - 1;
            //cboProfiles.SelectedIndex = _profileIndexCurrent;
            //_profileNameCurrent = cboProfiles.Text;
        }

        //private void btnWriteXml_Click(object sender, EventArgs e)
        //{

        //System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
        //settings.Indent = true; // For readable, indented XML
        //settings.IndentChars = "  "; // Use two spaces for indentation

        ////System.Xml.XmlWriter xmlWriter = System.Xml.XmlWriter.Create(_xmlFullPath, settings);
        ////xmlWriter.WriteStartDocument(); // Writes the XML declaration (e.g., <?xml version="1.0" encoding="utf-8"?>)
        ////xmlWriter.WriteStartElement("RootElement"); // Root element
        ////xmlWriter.WriteStartElement("Item");
        ////xmlWriter.WriteAttributeString("id", "1"); // Attribute for Item
        ////xmlWriter.WriteElementString("Name", "Product A"); // Child element with text content
        ////xmlWriter.WriteElementString("Price", "19.99");
        ////xmlWriter.WriteEndElement(); // End of Item

        ////xmlWriter.WriteStartElement("Item");
        ////xmlWriter.WriteAttributeString("id", "2");
        ////xmlWriter.WriteElementString("Name", "Product B");
        ////xmlWriter.WriteElementString("Price", "29.99");
        ////xmlWriter.WriteEndElement(); // End of Item

        ////xmlWriter.WriteEndElement(); // End of RootElement
        ////xmlWriter.WriteEndDocument(); // Closes the document

        ////MessageBox.Show("XML file created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


        //using (System.Xml.XmlWriter xmlWriter = System.Xml.XmlWriter.Create(_xmlFullPath, settings))
        //{
        //    xmlWriter.WriteStartDocument(); // Writes the XML declaration (e.g., <?xml version="1.0" encoding="utf-8"?>)
        //    xmlWriter.WriteStartElement("Profiles"); // Root element

        //    //xmlWriter.WriteStartElement("Profile");
        //    //xmlWriter.WriteAttributeString("id", "Profile01"); // Attribute for Item
        //    ////xmlWriter.WriteElementString("Name", "Product A"); // Child element with text content
        //    ////xmlWriter.WriteElementString("Price", "19.99");
        //    //xmlWriter.WriteEndElement(); // End of Item

        //    //xmlWriter.WriteStartElement("Profile");
        //    //xmlWriter.WriteAttributeString("id", "Profile02");
        //    ////xmlWriter.WriteElementString("Name", "Product B");
        //    ////xmlWriter.WriteElementString("Price", "29.99");
        //    //xmlWriter.WriteEndElement(); // End of Item

        //    xmlWriter.WriteEndElement(); // End of RootElement
        //    xmlWriter.WriteEndDocument(); // Closes the document

        //    stripStatus01.Text = "XML file created successfully";
        //}
        //}

        private void profileNewName()
        {
            string defaultName = "Enter Profile Name";

            _profileNameNew = Interaction.InputBox("Enter Profile name:", "New Profile", defaultName);
            // 'result' will contain the text entered by the user, or "Default Name" if cancelled or empty
            if (String.IsNullOrEmpty(_profileNameNew) || _profileNameNew == defaultName)
            {
                return;
            }

            if (profileCreate(_profileNameNew))
            {
                int profileIndex = cboProfiles.FindString(_profileNameNew);
                //cboProfiles.SelectedIndex = profileIndex;
                //_profileNameCurrent = _profileNameNew;
            }
            //profilesLoadList();

        }

        private bool profileCreate(string profileName)
        {
            bool ret = false;

            System.Xml.XmlNode xmlNodeParent = _xmlDocument.DocumentElement; // Gets the root element of the document

            if (xmlNodeParent != null)
            {
                _profileNameNew = profileName.Replace(" ", "_");
                System.Xml.XmlNode xmlNodeChild = _xmlDocument.CreateElement(_profileNameNew);

                System.Xml.XmlNode xmlNodeChildItem01 = _xmlDocument.CreateElement("Item01");
                xmlNodeChild.AppendChild(xmlNodeChildItem01);

                System.Xml.XmlNode xmlNodeChildItem02 = _xmlDocument.CreateElement("Item02");
                xmlNodeChild.AppendChild(xmlNodeChildItem02);

                System.Xml.XmlNode xmlNodeChildItem03 = _xmlDocument.CreateElement("Item03");
                xmlNodeChild.AppendChild(xmlNodeChildItem03);

                xmlNodeParent.AppendChild(xmlNodeChild);

                _xmlDocument.Save(_xmlFullPath);

                cboProfiles.Items.Add(_profileNameNew);

                //cboProfiles.SelectedIndex = cboProfiles.Items.Count-1;
                int profileIndex = cboProfiles.FindString(_profileNameNew);
                cboProfiles.SelectedIndex = profileIndex;

                ret = true;
            }

            return ret;
        }

        private bool profileSave()
        {
            bool ret = false;

            string profileName = cboProfiles.Text;


            System.Xml.XmlNode nodeItem01 = _xmlDocument.SelectSingleNode(String.Concat("//", profileName, "/Item01")); 
            nodeItem01.InnerText = txtItem01.Text;

            System.Xml.XmlNode nodeItem02 = _xmlDocument.SelectSingleNode(String.Concat("//", profileName, "/Item02")); 
            nodeItem02.InnerText = txtItem02.Text;

            System.Xml.XmlNode nodeItem03 = _xmlDocument.SelectSingleNode(String.Concat("//", profileName, "/Item03")); 
            nodeItem03.InnerText = txtItem03.Text;

            //if (nodeItem01 != null) //Should not happen. Assuming the specific child node has been created already
            //{
            // Or nodeToEdit.Value = "New Value"; // For attribute values or other node types
            //}

            _xmlDocument.Save(_xmlFullPath);

            //cboProfiles.Items.Add(_profileNameNew);

            ret = true;
            //}


            //System.Xml.XmlNode xmlNodeParent = _xmlDocument.DocumentElement; // Gets the root element of the document

            //if (xmlNodeParent != null)
            //{
            //    _profileNameNew = profileName.Replace(" ", "_");
            //    System.Xml.XmlNode xmlNodeChild = _xmlDocument.CreateElement(_profileNameNew);

            //    System.Xml.XmlNode xmlNodeChildItem01 = _xmlDocument.CreateElement("Item01");
            //    xmlNodeChild.AppendChild(xmlNodeChildItem01);

            //    System.Xml.XmlNode xmlNodeChildItem02 = _xmlDocument.CreateElement("Item02");
            //    xmlNodeChild.AppendChild(xmlNodeChildItem02);

            //    System.Xml.XmlNode xmlNodeChildItem03 = _xmlDocument.CreateElement("Item03");
            //    xmlNodeChild.AppendChild(xmlNodeChildItem03);

            //    xmlNodeParent.AppendChild(xmlNodeChild);

            //    _xmlDocument.Save(_xmlFullPath);

            //    cboProfiles.Items.Add(_profileNameNew);

            //    ret = true;
            //}

            return ret;
        }
        //xmlWriter.WriteStartElement("Profile");
        //xmlWriter.WriteAttributeString("id", "Profile01"); // Attribute for Item
        //                                                   //xmlWriter.WriteElementString("Name", "Product A"); // Child element with text content
        //                                                   //xmlWriter.WriteElementString("Price", "19.99");
        //xmlWriter.WriteEndElement(); // End of Item

        //xmlWriter.WriteStartElement("Profile");
        //xmlWriter.WriteAttributeString("id", "Profile02");
        ////xmlWriter.WriteElementString("Name", "Product B");
        ////xmlWriter.WriteElementString("Price", "29.99");
        //xmlWriter.WriteEndElement(); // End of Item


        private void btnProfileNew_Click(object sender, EventArgs e)
        {
            profileNewName();
        }

        private void btProfileSave_Click(object sender, EventArgs e)
        {
            profileSave();
        }

        private void btnProfileDelete_Click(object sender, EventArgs e)
        {
            // Display a message box with Yes/No buttons and a question icon
            DialogResult result = MessageBox.Show("Do you want to delete the selected Profile?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                profileDelete();
            }
            else if (result == DialogResult.No)
            {
                return;
            }
        }

        private void cboProfiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            //int profileIndex = cboProfiles.FindString(_profileNameNew);
            //cboProfiles.SelectedIndex = profileIndex;
            //_profileNameCurrent = cboProfiles.Text;
            profilesLoadValues();

        }

        private void profileDelete()
        {
            string profileName = cboProfiles.Text;

            System.Xml.XmlNode xmlNode = _xmlDocument.SelectSingleNode(String.Concat("//", profileName));
            xmlNode.ParentNode.RemoveChild(xmlNode);

            _xmlDocument.Save(_xmlFullPath);

            profilesLoadList();

            profilesLoadValues();
        }
    }
}
