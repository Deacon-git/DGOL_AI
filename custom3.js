/**
* ASS 000043-2017
*/
PCell.prototype.HideCellContent = function(hide, parent)
{
  if (this.IsCellHidden != hide)
  {
    this.IsCellHidden = hide;
    //
    var vs = this.ParentField.VisualStyle;
    //
    // Se sto nascondendo un bottone in lista
    // applico il DefaultPanelStyle perche' ha i bordi corretti
    if (vs.GetContrType() == 6 && hide && this.ParentField.ParentPanel.Status==RD3_Glb.PS_QBE && this.InList && this.ParentField.ListList)
    {
      while (vs.Derived)
        vs = vs.Derived;
    }
    //
    switch (this.ControlType)
    {
      case 2: // INPUT/TEXTAREA/SPAN
      {
        if (this.IsReadOnly)
        {
          this.IntCtrl.innerHTML = (hide ? "" : this.Text);
        }
        else
        {
          // Se nascondo la cella la disabilito in modo che non possa prendere il fuoco
          // Risolve il problema del cambio riga in QBE
          if (hide && this.ParentField.ParentPanel.Status==RD3_Glb.PS_QBE)
            this.IntCtrl.disabled = "disabled";
          else
          {
            // Su chrome non basta togliere l'attributo DISABLED
            if (this.IntCtrl.disabled && (RD3_Glb.IsChrome() || RD3_Glb.IsSafari()))
            {
              // Fa schifo ma non ho altro modo per obbligare WebKit ad aggiornare bene la cella
              var oldpar = this.IntCtrl.parentNode;
              var oldsib = this.IntCtrl.nextSibling;
              this.IntCtrl.parentNode.removeChild(this.IntCtrl);
              if (oldsib)
                oldpar.insertBefore(this.IntCtrl, oldsib);
              else
                oldpar.appendChild(this.IntCtrl);
            }
            //
            this.IntCtrl.removeAttribute("disabled");
          }
          //
          this.IntCtrl.value = (hide ? "" : this.Text);
        }
        //
        // Aggiorno attivatore ed ErrorBox
        if (hide)
        {
          // Se c'e' l'attivatore ed e' visibile
          if (this.ActObj && this.ActObjVisible)
          {
            this.ActObj.style.display = "none";
            this.ActObjVisible = false;
            //
            // E' stato nascosto l'attivatore... adatto l'input
            this.AdaptInputForAct();
          }
          //
          // Se c'e' l'ErrorBox
          if (this.ErrorBox)
            this.ErrorBox.style.display = "none";
        }
        else // Devo ripristinare la cella
        {
          // Non e' necessario ripristinare l'attivatore in quanto e' gia'
          // stato ripristinato dalla chiamata alla RenderEdit
          //
          // Ripristino l'error box
          if (this.ErrorBox)
            this.ErrorBox.style.display = "";
        }
      }
      break;
      
      case 3: // COMBO
        this.IntCtrl.HideContent(hide, this.ParentField.ParentPanel.Status==RD3_Glb.PS_QBE);
        //
        // Se ripristino, devo ridare il valore alla combo!
        // Io potrei non sentire modifiche dato che il TEXT potrebbe non cambiare!
        if (!hide)
          this.IntCtrl.SetText(this.Text, true, true);
      break;
      
      case 30: // DISABLEDCOMBO
      {
        // Nascondo i controlli interni
        var img = this.IntCtrl.firstChild;
        var span = img.nextSibling;
        img.style.display = (hide || img.style.left=="-999px" ? "none" : "");
        span.style.display = (hide ? "none" : "");
        //
        // Se devo nascondere, rimuovo eventuali onclick
        if (hide && this.IsCellClickable)
        {
          this.IsCellClickable = false;
          this.IntCtrl.onclick = null;
          this.IntCtrl.style.cursor = "default";
        }
      }
      break;
      
      case 4: // CHECK
      {
        this.SubIntCtrl.style.display = (hide ? "none" : "");
        //
        // Se nascondo il contenuto disabilito il check, perche' mettero' a false this.IsEnabled
        if(hide)
          this.SubIntCtrl.disabled = true;
      }
      break;

      case 5: // OPTION
      {
        // Cerco una value-list
        var vl = null;
        if (this.PValue)
          vl = this.PValue.GetValueList();
        if (!vl && this.OldPValue)
          vl = this.OldPValue.GetValueList();
        if (!vl)
          vl = this.ParentField.ValueList;
        if (vl)
        {
          vl.EnableOption(this.IntCtrl, this.IsEnabled, !hide);
          this.IsCtrlVisible = !hide;
        }
      }
      break;
      
      case 10: // BLOB
        if (this.SubIntCtrl)
          this.SubIntCtrl.style.display = (hide ? "none" : "");
      break;
      
      case 101: // FCK
        if (RD3_ServerParams.UseIDEditor)
          this.IntCtrl.HideContent(hide, this.ParentField.ParentPanel.Status==RD3_Glb.PS_QBE);
      break;
      
      case 6: // BUTTON
      //********************************************************
        this.IntCtrl.style.display = (hide ? "none" : "");
      //********************************************************
      break;
      
      case 111: // ListGroup Header
      {
        if (this.InList && hide && this.IntCtrl)
        {
          this.ClearElement(true);
          this.ControlType = -1;
          //
          // Dunque, sono qui perche' non ho il PVALUE e mi e' stato chiesto di nascondere la cella... che non c'e'!
          // Cosa posso fare? Creare un DIV "fittizio"
          this.IntCtrl = document.createElement("DIV");
          this.IntCtrl.className = "panel-field-value-list";
          parent.appendChild(this.IntCtrl);
          //
          var pf = this.ParentField;
          var w = pf.GetValueWidth(this.InList);
          var h = pf.GetValueHeight(this.InList);
          this.IntCtrl.style.width = (w>0 ? w-1 : 0) + "px";
          this.IntCtrl.style.height = (h>0 ? h-1 : 0) + "px";
          //
          // Non ho il PVALUE!
          vs.ApplyValueStyle(this.IntCtrl, this.InList, false, false, false, true, false, false, null, false, false, false, true);
          //
          // DIV fittizio!
          this.ControlType = 999;
        }
      }
      break;
      
      case -1:  // Nessun controllo!
        if (this.InList && hide && !this.IntCtrl)
        {
          // Dunque, sono qui perche' non ho il PVALUE e mi e' stato chiesto di nascondere la cella... che non c'e'!
          // Cosa posso fare? Creare un DIV "fittizio"
          this.IntCtrl = document.createElement("DIV");
          this.IntCtrl.className = "panel-field-value-list";
          parent.appendChild(this.IntCtrl);
          //
          var pf = this.ParentField;
          var w = pf.GetValueWidth(this.InList);
          var h = pf.GetValueHeight(this.InList);
          this.IntCtrl.style.width = (w>0 ? w-1 : 0) + "px";
          this.IntCtrl.style.height = (h>0 ? h-1 : 0) + "px";
          //
          // Non ho il PVALUE!
          vs.ApplyValueStyle(this.IntCtrl, this.InList, false, false, false, true, false, false, null, false, false, false, true);
          //
          // DIV fittizio!
          this.ControlType = 999;
        }
      break;
    }
    //
    // Se sto nascondendo, meglio aggiornare il colore di sfondo delle celle...
    // Magari ero su una riga che aveva qualche colore... e non basta svuotare l'input!
    if (hide && this.GetDOMObj())
    {
      // Se sono selezionata, devo aggiornare tutto!
      var onlyback = true;
      if (RD3_DesktopManager.WebEntryPoint.HilightedCell == this)
      {
        onlyback = false;
        this.SetInactive();
      }
      //
      vs.ApplyValueStyle(this.GetDOMObj(), this.InList, false, false, false, true, false, false, null, false, false, onlyback, true);
      //
      // Dovro' aggiornare il colore di sfondo di questa cella!
      this.VisualStyleSign = this.VisualStyleSign.substring(0, this.VisualStyleSign.indexOf("$") + 1);
      var dps = this.DynPropSign.split("|");
      dps[0] = "";
      this.DynPropSign = dps.join("|");
    }
    //
    // Se sto nascondendo e' meglio nascondere l'immagine di sfondo
    if (hide && this.BackGroundImage!="")
      this.SetBackGroundImage("");
    //
    // Se nascondo il contenuto, la cella non e' piu' abilitata, ne' mascherata
    if (hide)
    {
      this.IsEnabled = false;
      //
      // Se sono un Input quando mi nascondo divento non cliccabile
      if (this.ControlType==2)
      {
        this.IsCellClickable = false;
        this.IntCtrl.style.cursor = "default";
        this.IntCtrl.onclick = null;
      }
      //
      this.Mask = "";
      this.MaskType = "";
      this.MaskDataSign = "";
      //
      // Se nascondo un input con MaxLength>0 gli rimuovo l'attributo
      if (this.MaxLength > 0)
      {
        this.MaxLength = -1;
        //
        if (this.NumRows == 1)
          this.IntCtrl.removeAttribute("maxLength");
      }
      //
      if (this.Badge != "")
      {
        if (this.BadgeObj != null && this.BadgeObj.parentNode)
          this.BadgeObj.parentNode.removeChild(this.BadgeObj);
        this.BadgeObj = null;
        this.BadgeObjX = null;
        this.BadgeObjY = null;
        this.Badge = "";
      }
      //
      // Se nascondo il contenuto anche il Tooltip deve venire rimosso
      if (this.Tooltip != "")
        this.SetTooltip("");
    }
  }
}

/**
* END ASS 000043-2017
*/
